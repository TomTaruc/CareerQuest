using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CareerQuest.Assessment;
using CareerQuest.Core;

namespace CareerQuest.Interviews
{
    public class InterviewValidationResult
    {
        public bool IsValid;
        public string SanitizedText;
        public string ErrorMessage;
    }

    public class LocalStepOutcome
    {
        public string InterviewerAck;
        public string RecordedResponseId;
        public bool IsCompleted;
        public QuestionPayload NextQuestion;
        public InterviewAssessmentResult Result;
        public string ProviderMode;
        public string ProviderNotice;
    }

    /// <summary>
    /// Client-side interview state machine and deterministic offline fallback engine.
    /// Guarantees consistent progress, validation, follow-up limits, and seamless
    /// state preservation if the backend becomes unreachable mid-interview.
    /// </summary>
    public class InterviewStateMachine
    {
        private static readonly Regex WordRegex = new Regex("[A-Za-z0-9']+", RegexOptions.Compiled);
        private static readonly Regex CtrlCharRegex = new Regex(@"[\x00-\x08\x0b\x0c\x0e-\x1f\x7f]", RegexOptions.Compiled);

        private readonly CareerContentRepository _content;
        private readonly LocalAssessmentEngine _assessmentEngine;
        private readonly int _maxChars;
        private readonly int _maxFollowUps;

        public string InterviewId { get; private set; }
        public string SessionId { get; private set; }
        public string OriginalRoleId { get; private set; }
        public string Status { get; private set; } // in_progress, completed, cancelled
        public string ProviderMode { get; private set; } // gemini, demo, fallback
        public string ProviderNotice { get; private set; }
        public bool IsUsingOfflineFallback { get; private set; }
        public bool IsSubmitting { get; private set; }
        public int ActiveSequenceToken { get; private set; }

        public QuestionPayload CurrentQuestion { get; private set; }
        public InterviewAssessmentResult Result { get; private set; }
        public List<InterviewResponseRecord> RecordedResponses { get; } = new List<InterviewResponseRecord>();

        private InterviewBank _bank;
        private int _mainIndex; // 0-based
        private bool _followUpUsedForCurrent;
        private int _followUpsUsedTotal;
        private string _pendingFollowUpPrompt;
        private readonly HashSet<string> _processedRequestIds = new HashSet<string>();

        public InterviewStateMachine(
            CareerContentRepository content,
            LocalAssessmentEngine assessmentEngine,
            int maxChars = 1500,
            int maxFollowUps = 2)
        {
            _content = content;
            _assessmentEngine = assessmentEngine;
            _maxChars = maxChars;
            _maxFollowUps = maxFollowUps;
        }

        public void BeginNew(string sessionId, string careerId, bool preferDemo)
        {
            ActiveSequenceToken++;
            _bank = _content.GetInterviewBank(careerId)
                    ?? throw new ArgumentException($"Unsupported careerId '{careerId}'.");

            if (_bank.questions.Count < 6 || _bank.questions.Count > 8)
            {
                throw new InvalidOperationException("Question bank must contain 6 to 8 main questions.");
            }

            InterviewId = "local_" + Guid.NewGuid().ToString("N").Substring(0, 12);
            SessionId = sessionId;
            OriginalRoleId = careerId;
            Status = "in_progress";
            ProviderMode = preferDemo ? "demo" : "gemini";
            ProviderNotice = preferDemo
                ? "Demonstration Mode active: using deterministic local practice responses."
                : "Connecting to CareerQuest AI interview service...";
            IsUsingOfflineFallback = false;
            IsSubmitting = false;
            _mainIndex = 0;
            _followUpUsedForCurrent = false;
            _followUpsUsedTotal = 0;
            _pendingFollowUpPrompt = null;
            Result = null;
            RecordedResponses.Clear();
            _processedRequestIds.Clear();

            CurrentQuestion = BuildCurrentQuestionPayload();
        }

        public void SyncFromBackendStart(
            string interviewId,
            string providerMode,
            string providerNotice,
            QuestionPayload firstQuestion)
        {
            InterviewId = interviewId;
            ProviderMode = providerMode;
            ProviderNotice = providerNotice;
            IsUsingOfflineFallback = false;
            CurrentQuestion = firstQuestion;
        }

        public void ActivateOfflineFallback(string reason)
        {
            IsUsingOfflineFallback = true;
            ProviderMode = "fallback";
            ProviderNotice = "Live AI is unavailable. Continue in practice mode.";
        }

        public string GetDisplayModeLabel()
        {
            return ProviderMode switch
            {
                "gemini" => "Live AI",
                "demo" => "Demonstration",
                _ => "Fallback"
            };
        }

        /// <summary>
        /// Returns validated role-specific A/B/C assisted options for main questions and
        /// predefined follow-ups. Returns an empty list for dynamic live-AI follow-ups so
        /// unrelated canned choices are never shown (V1.1 Section 11).
        /// </summary>
        public List<string> GetCurrentAssistedOptions()
        {
            var result = new List<string>();
            if (CurrentQuestion == null || _bank == null || _mainIndex < 0 || _mainIndex >= _bank.questions.Count)
            {
                return result;
            }

            var q = _bank.questions[_mainIndex];
            if (!CurrentQuestion.isFollowUp)
            {
                if (q.options != null) result.AddRange(q.options);
                return result;
            }

            // Predefined follow-up (exact match to authored followUpPrompt) -> show authored followUpOptions.
            // Dynamically generated Live AI follow-up -> return empty so free-text input is used directly.
            bool matchesPredefined = !string.IsNullOrEmpty(q.followUpPrompt) &&
                                     string.Equals(CurrentQuestion.prompt?.Trim(), q.followUpPrompt.Trim(), StringComparison.OrdinalIgnoreCase);
            if (matchesPredefined && q.followUpOptions != null)
            {
                result.AddRange(q.followUpOptions);
            }
            return result;
        }

        public bool TryLockSubmission()
        {
            if (IsSubmitting || Status != "in_progress") return false;
            IsSubmitting = true;
            return true;
        }

        public void UnlockSubmission()
        {
            IsSubmitting = false;
        }

        public InterviewValidationResult ValidateAnswer(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return new InterviewValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Please type a brief response, or click Skip Question."
                };
            }

            string cleaned = CtrlCharRegex.Replace(rawInput, "").Trim();
            if (cleaned.Length < 2)
            {
                return new InterviewValidationResult
                {
                    IsValid = false,
                    ErrorMessage = "Please enter at least 2 characters, or use Skip Question."
                };
            }

            if (cleaned.Length > _maxChars)
            {
                return new InterviewValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"Please keep your response under {_maxChars:N0} characters (currently {cleaned.Length:N0})."
                };
            }

            return new InterviewValidationResult
            {
                IsValid = true,
                SanitizedText = cleaned
            };
        }

        /// <summary>
        /// Records a response synced from the online backend (keeping local history in sync
        /// in case the network drops on a later turn).
        /// </summary>
        public void ApplyBackendStep(
            string answerText,
            bool isSkipped,
            string recordedResponseId,
            string providerMode,
            string providerNotice,
            bool isCompleted,
            QuestionPayload nextQuestion,
            InterviewAssessmentResult backendResult,
            string answerSource = "custom")
        {
            if (CurrentQuestion != null)
            {
                RecordedResponses.Add(new InterviewResponseRecord
                {
                    responseId = string.IsNullOrEmpty(recordedResponseId)
                        ? $"resp_{RecordedResponses.Count + 1:02d}"
                        : recordedResponseId,
                    questionId = CurrentQuestion.questionId,
                    mainQuestionIndex = CurrentQuestion.mainQuestionIndex,
                    isFollowUp = CurrentQuestion.isFollowUp,
                    answerText = isSkipped ? "" : answerText,
                    isSkipped = isSkipped,
                    answerSource = isSkipped ? "custom" : (string.IsNullOrEmpty(answerSource) ? "custom" : answerSource)
                });
            }

            ProviderMode = providerMode;
            ProviderNotice = providerNotice;

            if (isCompleted)
            {
                Status = "completed";
                CurrentQuestion = null;
                Result = backendResult;
            }
            else if (nextQuestion != null)
            {
                CurrentQuestion = nextQuestion;
                _mainIndex = Math.Max(0, nextQuestion.mainQuestionIndex - 1);
                _followUpsUsedTotal = nextQuestion.followUpCountUsed;
                _followUpUsedForCurrent = nextQuestion.isFollowUp;
                _pendingFollowUpPrompt = nextQuestion.isFollowUp ? nextQuestion.prompt : null;
            }
        }

        /// <summary>
        /// Executes one answer step locally (Demo or Offline Fallback mode) while preserving
        /// any answers already submitted earlier in the interview.
        /// </summary>
        public LocalStepOutcome SubmitAnswerLocally(string sanitizedAnswer, string requestId, string answerSource = "custom")
        {
            if (Status != "in_progress" || CurrentQuestion == null)
            {
                throw new InvalidOperationException("Interview is not active.");
            }
            if (!string.IsNullOrEmpty(requestId) && !_processedRequestIds.Add(requestId))
            {
                return new LocalStepOutcome
                {
                    InterviewerAck = "Your answer was already recorded.",
                    IsCompleted = Status == "completed",
                    NextQuestion = CurrentQuestion,
                    Result = Result,
                    ProviderMode = ProviderMode,
                    ProviderNotice = ProviderNotice
                };
            }

            var cur = CurrentQuestion;
            string respId = $"resp_{RecordedResponses.Count + 1:02d}_{Guid.NewGuid().ToString("N").Substring(0, 4)}";
            RecordedResponses.Add(new InterviewResponseRecord
            {
                responseId = respId,
                questionId = cur.questionId,
                mainQuestionIndex = cur.mainQuestionIndex,
                isFollowUp = cur.isFollowUp,
                answerText = sanitizedAnswer,
                isSkipped = false,
                answerSource = string.IsNullOrEmpty(answerSource) ? "custom" : answerSource
            });

            int wordCount = WordRegex.Matches(sanitizedAnswer).Count;
            bool canFollowUp = !cur.isFollowUp
                               && !_followUpUsedForCurrent
                               && _followUpsUsedTotal < _maxFollowUps
                               && wordCount >= 5;

            string ack;
            if (canFollowUp)
            {
                _pendingFollowUpPrompt = _bank.questions[_mainIndex].followUpPrompt;
                _followUpUsedForCurrent = true;
                _followUpsUsedTotal++;
                ack = "Thanks for explaining your thinking — let me ask one quick follow-up.";
            }
            else
            {
                _pendingFollowUpPrompt = null;
                _followUpUsedForCurrent = false;
                _mainIndex++;
                ack = wordCount < 5
                    ? "Thanks for sharing a quick thought! Let's move to the next question."
                    : "Thank you for walking me through your approach.";
            }

            return FinalizeLocalStep(ack, respId);
        }

        public LocalStepOutcome SkipQuestionLocally(string requestId)
        {
            if (Status != "in_progress" || CurrentQuestion == null)
            {
                throw new InvalidOperationException("Interview is not active.");
            }
            if (!string.IsNullOrEmpty(requestId) && !_processedRequestIds.Add(requestId))
            {
                return new LocalStepOutcome
                {
                    InterviewerAck = "Question already skipped.",
                    IsCompleted = Status == "completed",
                    NextQuestion = CurrentQuestion,
                    Result = Result,
                    ProviderMode = ProviderMode,
                    ProviderNotice = ProviderNotice
                };
            }

            var cur = CurrentQuestion;
            string respId = $"skip_{RecordedResponses.Count + 1:02d}_{Guid.NewGuid().ToString("N").Substring(0, 4)}";
            RecordedResponses.Add(new InterviewResponseRecord
            {
                responseId = respId,
                questionId = cur.questionId,
                mainQuestionIndex = cur.mainQuestionIndex,
                isFollowUp = cur.isFollowUp,
                answerText = "",
                isSkipped = true
            });

            _pendingFollowUpPrompt = null;
            _followUpUsedForCurrent = false;
            _mainIndex++;

            return FinalizeLocalStep("No problem at all — let's move on to the next question.", respId);
        }

        public void Cancel()
        {
            ActiveSequenceToken++;
            Status = "cancelled";
            IsSubmitting = false;
            CurrentQuestion = null;
        }

        private LocalStepOutcome FinalizeLocalStep(string ack, string respId)
        {
            CurrentQuestion = BuildCurrentQuestionPayload();
            if (CurrentQuestion == null)
            {
                Status = "completed";
                string mode = ProviderMode == "demo" ? "demo" : "fallback";
                Result = _assessmentEngine.Evaluate(
                    InterviewId,
                    SessionId,
                    OriginalRoleId,
                    mode,
                    RecordedResponses
                );
                return new LocalStepOutcome
                {
                    InterviewerAck = ack,
                    RecordedResponseId = respId,
                    IsCompleted = true,
                    NextQuestion = null,
                    Result = Result,
                    ProviderMode = mode,
                    ProviderNotice = ProviderNotice
                };
            }

            return new LocalStepOutcome
            {
                InterviewerAck = ack,
                RecordedResponseId = respId,
                IsCompleted = false,
                NextQuestion = CurrentQuestion,
                Result = null,
                ProviderMode = ProviderMode,
                ProviderNotice = ProviderNotice
            };
        }

        private QuestionPayload BuildCurrentQuestionPayload()
        {
            if (Status != "in_progress" || _bank == null || _mainIndex >= _bank.questions.Count)
            {
                return null;
            }
            var q = _bank.questions[_mainIndex];
            if (!string.IsNullOrEmpty(_pendingFollowUpPrompt))
            {
                return new QuestionPayload
                {
                    questionId = q.id + "_fu",
                    mainQuestionIndex = q.index,
                    totalMainQuestions = _bank.questions.Count,
                    isFollowUp = true,
                    prompt = _pendingFollowUpPrompt,
                    followUpCountUsed = _followUpsUsedTotal,
                    maxFollowUps = _maxFollowUps
                };
            }
            return new QuestionPayload
            {
                questionId = q.id,
                mainQuestionIndex = q.index,
                totalMainQuestions = _bank.questions.Count,
                isFollowUp = false,
                prompt = q.prompt,
                followUpCountUsed = _followUpsUsedTotal,
                maxFollowUps = _maxFollowUps
            };
        }
    }
}
