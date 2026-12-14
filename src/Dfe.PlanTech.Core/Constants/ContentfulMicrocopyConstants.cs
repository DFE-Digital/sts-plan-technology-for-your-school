using System.Diagnostics.CodeAnalysis;

namespace Dfe.PlanTech.Core.Constants;

[ExcludeFromCodeCoverage]
public static class ContentfulMicrocopyConstants
{
    // Keys
    public const string HomeHeader = "homeHeader";
    public const string HomeCardStatusSingleNotStarted = "cardStatusSingleNotStarted";
    public const string HomeCardStatusMultipleNotStarted = "cardStatusMultipleNotStarted";
    public const string HomeCardStatusContinue = "cardStatusContinue";
    public const string HomeCardStatusViewRecommendations = "cardStatusViewRecommendations";

    public const string LandingPageHeader = "landingHeader";
    public const string LandingPageBackLink = "landingBackLink";
    public const string LandingPagePrintLink = "landingPrintLink";
    public const string LandingPageInsetIntroNotStarted = "insetIntroNotStarted";
    public const string LandingPageInsetIntroContinue = "insetIntroContinue";
    public const string LandingPageTopicLinkNotStarted = "topicLinkNotStarted";
    public const string LandingPageTopicIntroContinue = "topicIntroContinue";
    public const string LandingPageTopicIntroContinueNoEstablishment =
        "topicIntroContinueNoEstablishment";
    public const string LandingPageTopicLinkContinue = "topicLinkContinue";
    public const string LandingPageTopicIntroCompleted = "topicIntroCompleted";
    public const string LandingPageTopicIntroCompletedNoEstablishment =
        "topicIntroCompletedNoEstablishment";
    public const string LandingPageTopicLinkCompleted = "topicLinkCompleted";
    public const string LandingPageSuccessPanelHeader = "successHeader";
    public const string LandingPageSuccessPanelBody = "successBody";

    public const string SingleRecommendationPrintLink = "printLinkSingle";
    public const string SingleRecommendationPrintAllLink = "printLinkTopic";
    public const string SingleRecommendationSuccessHeader = "successStatus";
    public const string SingleRecommendationPosition = "recommendationPosition";
    public const string SingleRecommendationStatusQuestion = "recommendationStatusQuestions";
    public const string SingleRecommendationStatusButton = "recommendationStatusButton";
    public const string SingleRecommendationHistoryHeader = "recommendationHistoryHeader";
    public const string SingleRecommendationStatusHint = "recommendationStatusHint";
    public const string SingleRecommendationCommentLabel = "recommendationCommentLabel";
    public const string SingleRecommendationCommentHint = "recommendationCommentHint";
    public const string SingleRecommendationHistoryInitial = "recommendationHistoryInitialStatus";
    public const string SingleRecommendationHistoryAnswer = "recommendationHistoryAnswer";
    public const string SingleRecommendationHistoryChange = "recommendationHistoryChange";
    public const string SingleRecommendationHistoryReason = "recommendationHistoryReason";

    public const string ViewAnswersHeader = "answersHeader";
    public const string ViewAnswersIntroText = "answersIntroText";
    public const string ViewAnswersIntroMore = "answersIntroMore";
    public const string ViewAnswersBackToRecs = "answersBackButton";

    public const string ContinueHeader = "continueHeader";
    public const string ContinueIntroText = "continueIntroText";
    public const string ContinueAnswersHeader = "continueAnswersHeader";
    public const string ContinueInfoText = "continueInfoText";
    public const string ContinueInfoMore = "continueInfoMore";
    public const string ContinueContinueButton = "continueContinueButton";
    public const string ContinueRestartButton = "continueRestartButton";

    public const string CheckAnswersChangeLink = "checkAnswersChangeLink";
    public const string CheckAnswersSubmitButton = "checkAnswersSubmitButton";

    public const string CateogoryPrintSectionNotStarted = "printNotStarted";
    public const string CategoryPrintSectionInProgress = "printContinue";
    public const string CategoryPrintSectionCompleted = "printCompleted";

    public const string GroupsSelectHeader = "matSelect";
    public const string GroupsSelectBody = "matBody";
    public const string GroupsSelectRecommendationCount = "matCount";
    public const string GroupsSelectContactUs = "matContact";

    public const string PhaseBannerText = "phaseBannerText";
    public const string PhaseBannerLink = "phaseBannerLink";
    public const string PhaseBannerLinkText = "phaseBannerLinkText";

    public const string SchoolSummarySuccessBody = "schoolSummarySuccessBody";
    public const string SchoolSummaryHeader = "summaryHeader";
    public const string SchoolSummaryRecLink = "schoolSummaryRecLink";
    public const string SchoolSummarySubmitAnotherBody = "schoolSummarySubmitAnotherBody";
    public const string MatSummarySuccessBody = "matSummarySuccessBody";
    public const string MatSummaryRecLinkIntro = "matSummaryRecLinkIntro";
    public const string MatSummarySubmitAnotherBody = "matSummarySubmitAnotherBody";
    public const string SummaryRecHeader = "summaryRecHeader";
    public const string SummaryRecBody = "summaryRecBody";
    public const string SummarySubmitAnotherHeading = "summarySubmitAnotherHeading";

    public const string msmTopicStartHeading = "msmTopicStartHeading";
    public const string msmTopicStartText1 = "msmTopicStartText1";
    public const string msmTopicStartText2 = "msmTopicStartText2";

    public const string GroupsSelectSchoolsToAssessHeader = "msmSelectHeader";
    public const string GroupsSelectSchoolsToAssessBackLink = "msmSelectBack";
    public const string GroupsSelectSchoolsToAssessHint = "msmSelectHint";
    public const string GroupsSelectSchoolsToAssessSchoolHint = "msmSelectSchoolHint";
    public const string GroupsSelectSchoolsToAssessCheckboxAll = "msmSelectCheckboxAll";
    public const string GroupsSelectSchoolsToAssessWarning = "msmSelectWarning";
    public const string GroupsSelectSchoolsToAssessContinue = "msmSelectSchoolContinue";
    public const string GroupsSelectSchoolsToAssessNoSelectionError = "msmErrorNoSelection";
    public const string GroupsSelectSchoolsToAssessConflictError = "msmErrorConflictingSelection";

    public const string GroupsUpdateStatusSelectedSchoolsText = "mssSelectedSchoolTextHeader";
    public const string GroupsUpdateStatusSuccessPanelText = "mssUpdateStatusSuccessPanelText";

    public const string GroupsSelectSchoolsToUpdateStatusHeader = "mssSelectHeader";
    public const string GroupsSelectSchoolsToUpdateStatusBackLink = "mssSelectBack";
    public const string GroupsSelectSchoolsToUpdateStatusHelpText = "mssSelectHelpText";
    public const string GroupsSelectSchoolsToUpdateStatusContinue = "mssSelectSchoolContinue";
    public const string GroupsSelectSchoolsToUpdateStatusPreContinueButtonText =
        "mssSelectSchoolPreContinueButtonText";
    public const string GroupsSelectSchoolsToUpdateStatusNoSelectionError =
        "mssSelectErrorNoSelection";

    public const string GroupsSelectStatusHeader = "mssSelectStatusHeader";
    public const string GroupsSelectStatusBackLink = "mssSelectStatusBack";
    public const string GroupsSelectStatusContinue = "mssSelectStatusContinue";
    public const string GroupsSelectStatusPreContinueButtonText =
        "mssSelectStatusPreContinueButtonText";

    public const string GroupRecommendationProgressHeading = "mssRecommendationProgressHeading";
    public const string GroupRecommendationProgressSchoolHeading =
        "mssRecommendationProgressSchoolHeading";
    public const string GroupRecommendationProgressLastUpdatedHeading =
        "mssRecommendationProgressLastUpdatedHeading";
    public const string GroupRecommendationProgressStatusHeading =
        "mssRecommendationProgressStatusHeading";
    public const string GroupRecommendationUpdateStatusLink = "mssRecommendationUpdateStatusLink";

    public const string GroupsSelectSelfAssessmentBackLink = "msmSelectAssessmentBackLink";

    public const string GroupsSelectViewRecommendations = "mssSelectViewRecommendations";
    public const string GroupsSelectTrackProgress = "mssSelectTrackProgress";

    public const string GroupsSelectSchoolRecsHeader = "mssGroupsSelectSchoolRecsHeader";
    public const string GroupsSelectSelectSelfAssessmentAllSubmitted =
        "mssSelectSelectSelfAssessmentAllSubmitted";

    public const string GroupsStandardsListHeader = "mssStandardsListHeader";
    public const string GroupsStandardsListBody = "mssStandardsListBody";
    public const string GroupsStandardsListCategoriesHeader = "mssStandardsListCategoriesHeader";
    public const string MatLandingPageInsetIntro = "mssLandingInsetIntro";
    public const string MatLandingPageInsetOutstanding = "mssLandingInsetOutstanding";
    public const string MatLandingPageTopicOutstanding = "mssLandingTopicOutstanding";
    public const string MatLandingPageTopicOutstandingCount = "mssLandingTopicOutstandingCount";
    public const string MatLandingPageTopicSubmitLink = "mssLandingTopicSubmitLink";
    public const string MatLandingPageTopicStartLink = "mssLandingTopicStartLink";

    // Fallback text
    private const string EmptyFallback = "";

    private const string CardsFallback = "Go to standard";

    private const string TopicLinksFallback =
        "Start, continue or view answers for this self-assessment";
    private const string PrintLinksFallback = "Print all recommendations";
    private const string SuccessHeaderFallback = "Your self-assessment is complete";
    private const string LandingPageBackLinkFallback = "Back to choose a standard";

    private const string GroupsSelectHeaderFallback =
        "Submit self-assessments and view recommendations";

    private const string GroupsSelectBodyFallback =
        "You can submit self-assessments and update recommendation statuses for one or more schools at a time.";
    private const string GroupsSelectSchoolRecsHeaderFallback = "Your schools";

    private const string PrintSectionIncompleteFallback =
        "The self-assessment must be completed before recommendations are available.";

    private const string PrintSingleLinkFallback = "Print this recommendation";
    private const string StatusUpdatedFallback = "Recommendation updated";
    private const string RecommendationStatusQuestionFallback =
        "Have you completed this recommendation?";
    private const string RecommendationStatusButtonFallback = "Update status";
    private const string RecommendationHistoryHeaderFallback = "Recent activity";
    private const string RecommendationCommentLabelFallback = "Add a comment";
    private const string RecommendationCommentHintFallback =
        "Anyone who uses the service for your school will be able to see comments. Do not include personal or sensitive information, like email addresses or account details.";
    private const string RecommendationHistoryInitialFallback =
        "Status set based on self assessment.";
    private const string RecommendationHistoryChangeFallback = "Status changed.";

    private const string ViewAnswersHeaderFallback = "View your answers";
    private const string ViewAnswersBackToRecsFallback = "Back to recommendations";

    private const string CheckAnswersChangeLinkFallback = "Change";
    private const string CheckAnswersSubmitButtonFallback = "Submit and view recommendations";

    private const string ContinueHeaderFallback = "Continue self-assessment";
    private const string ContinueAnswersHeaderFallback = "Your self-assessment answers";
    private const string ContinueContinueButtonFallback = "Continue self-assessment";
    private const string ContinueRestartButtonFallback = "Restart self-assessment";

    private const string MsmTopicStartHeadingFallback = "Submit a self-assessment for your schools";
    private const string MsmTopicStartText1Fallback =
        "You can submit the self-assessment for one or more schools.";
    private const string MsmTopicStartText2Fallback =
        "If a self-assessment has been started but not submitted for a school, you can check their answers or submit a new self-assessment for them.";

    private const string GroupsUpdateStatusSelectedSchoolsTextFallback =
        "You are updating the recommendation status for these schools";
    private const string GroupsUpdateStatusSuccessPanelTextFallback =
        "Recommendation status have been updated";

    private const string GroupsSelectSchoolsToAssessBackLinkFallback = "Back";
    private const string GroupsSelectSchoolsToAssessHeaderFallback =
        "Which schools do you want to submit the self-assessment for?";
    private const string GroupsSelectSchoolsToAssessCheckboxAllFallback =
        "Submit self-assessment for all schools without a submission";
    private const string GroupsSelectSchoolsToAssessWarningFallback =
        "Starting a new self-assessment will replace any previous answers.";
    private const string GroupsSelectSchoolsToAssessContinueFallback = "Continue";
    private const string GroupsSelectSchoolsToAssessNoSelectionErrorFallback =
        "Select one, more or all schools";
    private const string GroupsSelectSchoolsToAssessConflictErrorFallback =
        "Select one or more schools, or select 'Submit self-assessment for all schools without a submission'";

    private const string GroupsSelectSelfAssessmentBackLinkFallback = "Back to home";

    private const string GroupsSelectSchoolsToUpdateStatusBackLinkFallback = "Back";
    private const string GroupsSelectSchoolsToUpdateStatusHeaderFallback =
        "Which schools do you want to update the status of?";
    private const string GroupsSelectSchoolsToUpdateStatusHelpTextFallback =
        "You can update the recommendation status for schools that have completed this self-assessment. Select one, more or all schools.";
    private const string GroupsSelectSchoolsToUpdateStatusPreContinueButtonTextFallback =
        "Anyone who uses the service for your school will be able to see status updates.";
    private const string GroupsSelectSchoolsToUpdateStatusContinueFallback = "Continue";
    private const string GroupsSelectSchoolsToUpdateStatusNoSelectionErrorFallback =
        "Select one, more or all schools";

    private const string GroupsSelectStatusBackLinkFallback = "Back";
    private const string GroupsSelectStatusHeaderFallback =
        "Have your schools completed this recommendation?";
    private const string GroupsSelectStatusPreContinueButtonTextFallback =
        "You're updating the recommendation status for these schools:";
    private const string GroupsSelectStatusContinueFallback = "Update Status";

    private const string GroupsSelectViewRecommendationsFallback = "Your schools";
    private const string GroupsSelectTrackProgressFallback =
        "Select a school to track their progress towards meeting the core standards.";
    private const string GroupsSelectSelectSelfAssessmentAllSubmittedFallback =
        "All self-assessments submitted";

    private const string GroupsStandardsListHeaderFallback = "Plan technology for your school";
    private const string GroupsStandardsListBodyFallback =
        "Submit self-assessments to get recommendations and track your progress towards meeting the core standards";
    private const string GroupsStandardsListCategoriesHeaderFallback =
        "View recommendations and track progress";
    private const string GroupRecommendationProgressHeadingFallback = "Your schools' progress";
    private const string GroupRecommendationProgressSchoolHeadingFallback = "School";
    private const string GroupRecommendationProgressLastUpdatedHeadingFallback = "Last updated";
    private const string GroupRecommendationProgressStatusHeadingFallback = "Status";
    private const string GroupRecommendationUpdateStatusLinkFallback =
        "Update recommendation status for one or more schools";

    public const string SchoolSummarySuccessBodyFallback = "Self-assessment has been submitted";
    public const string SchoolSummaryHeaderFallback = "What to do next";
    public const string SchoolSummaryRecLinkFallback = "View the recommendations";
    public const string SchoolSummarySubmitAnotherBodyFallback =
        "Submit self-assessments to get recommendations and track your school's progress towards meeting the standards.";
    public const string MatSummarySuccessBodyFallback =
        "Self-assessment has been submitted for the schools";
    public const string MatSummaryRecLinkIntroFallback = "View recommendations:";
    public const string MatSummarySubmitAnotherBodyFallback =
        "Self-assessments are required for some schools in your trust.";
    public const string SummaryRecHeaderFallback = "View recommendations and track progress";
    public const string SummaryRecBodyFallback =
        "Completing recommendations will help you meet the {{category}} standard.";
    public const string SummarySubmitAnotherHeadingFallback = "Submit another self-assessment";

    private const string MatLandingPageInsetIntroFallback =
        "You can view and update the recommendation status for schools that have submitted each self-assessment.";
    private const string MatLandingPageInsetOutstandingFallback =
        "Submit the remaining self-assessments to track all schools' progress towards meeting the standard.";
    private const string MatLandingPageTopicOutstandingFallback =
        "Self-assessment required for all schools.";
    private const string MatLandingPageTopicOutstandingCountFallback =
        "Self-assessment required for some schools.";
    private const string MatLandingPageTopicSubmitLinkFallback =
        "Submit self-assessment for schools.";
    private const string MatLandingPageTopicStartLinkFallback =
        "Start self-assessment for schools.";

    public static readonly IReadOnlyDictionary<string, string> FallbackText = new Dictionary<
        string,
        string
    >
    {
        { HomeHeader, EmptyFallback },
        { HomeCardStatusSingleNotStarted, CardsFallback },
        { HomeCardStatusMultipleNotStarted, CardsFallback },
        { HomeCardStatusContinue, CardsFallback },
        { HomeCardStatusViewRecommendations, CardsFallback },
        { LandingPageHeader, EmptyFallback },
        { LandingPageBackLink, LandingPageBackLinkFallback },
        { LandingPagePrintLink, PrintLinksFallback },
        { LandingPageInsetIntroNotStarted, EmptyFallback },
        { LandingPageInsetIntroContinue, EmptyFallback },
        { LandingPageTopicLinkNotStarted, TopicLinksFallback },
        { LandingPageTopicIntroContinue, EmptyFallback },
        { LandingPageTopicIntroContinueNoEstablishment, EmptyFallback },
        { LandingPageTopicLinkContinue, TopicLinksFallback },
        { LandingPageTopicIntroCompleted, EmptyFallback },
        { LandingPageTopicIntroCompletedNoEstablishment, EmptyFallback },
        { LandingPageTopicLinkCompleted, TopicLinksFallback },
        { LandingPageSuccessPanelHeader, SuccessHeaderFallback },
        { LandingPageSuccessPanelBody, EmptyFallback },
        { SingleRecommendationPrintLink, PrintSingleLinkFallback },
        { SingleRecommendationPrintAllLink, PrintLinksFallback },
        { SingleRecommendationSuccessHeader, StatusUpdatedFallback },
        { SingleRecommendationPosition, EmptyFallback },
        { SingleRecommendationStatusQuestion, RecommendationStatusQuestionFallback },
        { SingleRecommendationStatusButton, RecommendationStatusButtonFallback },
        { SingleRecommendationHistoryHeader, RecommendationHistoryHeaderFallback },
        { SingleRecommendationStatusHint, EmptyFallback },
        { SingleRecommendationCommentLabel, RecommendationCommentLabelFallback },
        { SingleRecommendationCommentHint, RecommendationCommentHintFallback },
        { SingleRecommendationHistoryInitial, RecommendationHistoryInitialFallback },
        { SingleRecommendationHistoryAnswer, EmptyFallback },
        { SingleRecommendationHistoryChange, RecommendationHistoryChangeFallback },
        { SingleRecommendationHistoryReason, EmptyFallback },
        { ViewAnswersHeader, ViewAnswersHeaderFallback },
        { ViewAnswersIntroText, EmptyFallback },
        { ViewAnswersIntroMore, EmptyFallback },
        { ViewAnswersBackToRecs, ViewAnswersBackToRecsFallback },
        { ContinueHeader, ContinueHeaderFallback },
        { ContinueIntroText, EmptyFallback },
        { ContinueAnswersHeader, ContinueAnswersHeaderFallback },
        { ContinueInfoText, EmptyFallback },
        { ContinueInfoMore, EmptyFallback },
        { ContinueContinueButton, ContinueContinueButtonFallback },
        { ContinueRestartButton, ContinueRestartButtonFallback },
        { CheckAnswersChangeLink, CheckAnswersChangeLinkFallback },
        { CheckAnswersSubmitButton, CheckAnswersSubmitButtonFallback },
        { CateogoryPrintSectionNotStarted, PrintSectionIncompleteFallback },
        { CategoryPrintSectionInProgress, PrintSectionIncompleteFallback },
        { CategoryPrintSectionCompleted, EmptyFallback },
        { GroupsSelectHeader, GroupsSelectHeaderFallback },
        { GroupsSelectBody, GroupsSelectBodyFallback },
        { GroupsSelectRecommendationCount, EmptyFallback },
        { GroupsSelectContactUs, EmptyFallback },
        { msmTopicStartHeading, MsmTopicStartHeadingFallback },
        { msmTopicStartText1, MsmTopicStartText1Fallback },
        { msmTopicStartText2, MsmTopicStartText2Fallback },
        { GroupsSelectSchoolsToAssessBackLink, GroupsSelectSchoolsToAssessBackLinkFallback },
        { GroupsSelectSchoolsToAssessHeader, GroupsSelectSchoolsToAssessHeaderFallback },
        { GroupsSelectSchoolsToAssessHint, EmptyFallback },
        { GroupsSelectSchoolsToAssessSchoolHint, EmptyFallback },
        { GroupsSelectSchoolsToAssessCheckboxAll, GroupsSelectSchoolsToAssessCheckboxAllFallback },
        { GroupsSelectSchoolsToAssessWarning, GroupsSelectSchoolsToAssessWarningFallback },
        { GroupsSelectSchoolsToAssessContinue, GroupsSelectSchoolsToAssessContinueFallback },
        {
            GroupsSelectSchoolsToAssessNoSelectionError,
            GroupsSelectSchoolsToAssessNoSelectionErrorFallback
        },
        {
            GroupsSelectSchoolsToAssessConflictError,
            GroupsSelectSchoolsToAssessConflictErrorFallback
        },
        { GroupsSelectViewRecommendations, GroupsSelectViewRecommendationsFallback },
        { GroupsSelectTrackProgress, GroupsSelectTrackProgressFallback },
        { GroupsSelectSchoolRecsHeader, GroupsSelectSchoolRecsHeaderFallback },
        {
            GroupsSelectSelectSelfAssessmentAllSubmitted,
            GroupsSelectSelectSelfAssessmentAllSubmittedFallback
        },
        { GroupsStandardsListHeader, GroupsStandardsListHeaderFallback },
        { GroupsStandardsListBody, GroupsStandardsListBodyFallback },
        { GroupsStandardsListCategoriesHeader, GroupsStandardsListCategoriesHeaderFallback },
        { GroupRecommendationProgressHeading, GroupRecommendationProgressHeadingFallback },
        {
            GroupRecommendationProgressSchoolHeading,
            GroupRecommendationProgressSchoolHeadingFallback
        },
        {
            GroupRecommendationProgressLastUpdatedHeading,
            GroupRecommendationProgressLastUpdatedHeadingFallback
        },
        {
            GroupRecommendationProgressStatusHeading,
            GroupRecommendationProgressStatusHeadingFallback
        },
        { GroupRecommendationUpdateStatusLink, GroupRecommendationUpdateStatusLinkFallback },
        { SchoolSummarySuccessBody, SchoolSummarySuccessBodyFallback },
        { SchoolSummaryHeader, SchoolSummaryHeaderFallback },
        { SchoolSummaryRecLink, SchoolSummaryRecLinkFallback },
        { SchoolSummarySubmitAnotherBody, SchoolSummarySubmitAnotherBodyFallback },
        { MatSummarySuccessBody, MatSummarySuccessBodyFallback },
        { MatSummaryRecLinkIntro, MatSummaryRecLinkIntroFallback },
        { MatSummarySubmitAnotherBody, MatSummarySubmitAnotherBodyFallback },
        { SummaryRecHeader, SummaryRecHeaderFallback },
        { SummaryRecBody, SummaryRecBodyFallback },
        { SummarySubmitAnotherHeading, SummarySubmitAnotherHeadingFallback },
        { GroupsSelectSelfAssessmentBackLink, GroupsSelectSelfAssessmentBackLinkFallback },
        { MatLandingPageInsetIntro, MatLandingPageInsetIntroFallback },
        { MatLandingPageInsetOutstanding, MatLandingPageInsetOutstandingFallback },
        { MatLandingPageTopicOutstanding, MatLandingPageTopicOutstandingFallback },
        { MatLandingPageTopicOutstandingCount, MatLandingPageTopicOutstandingCountFallback },
        { MatLandingPageTopicSubmitLink, MatLandingPageTopicSubmitLinkFallback },
        { MatLandingPageTopicStartLink, MatLandingPageTopicStartLinkFallback },
        {
            GroupsSelectSchoolsToUpdateStatusHeader,
            GroupsSelectSchoolsToUpdateStatusHeaderFallback
        },
        {
            GroupsSelectSchoolsToUpdateStatusHelpText,
            GroupsSelectSchoolsToUpdateStatusHelpTextFallback
        },
        {
            GroupsSelectSchoolsToUpdateStatusBackLink,
            GroupsSelectSchoolsToUpdateStatusBackLinkFallback
        },
        {
            GroupsSelectSchoolsToUpdateStatusContinue,
            GroupsSelectSchoolsToUpdateStatusContinueFallback
        },
        {
            GroupsSelectSchoolsToUpdateStatusPreContinueButtonText,
            GroupsSelectSchoolsToUpdateStatusPreContinueButtonTextFallback
        },
        {
            GroupsSelectSchoolsToUpdateStatusNoSelectionError,
            GroupsSelectSchoolsToUpdateStatusNoSelectionErrorFallback
        },
        { GroupsUpdateStatusSelectedSchoolsText, GroupsUpdateStatusSelectedSchoolsTextFallback },
        {
            GroupsSelectStatusPreContinueButtonText,
            GroupsSelectStatusPreContinueButtonTextFallback
        },
        { GroupsSelectStatusHeader, GroupsSelectStatusHeaderFallback },
        { GroupsSelectStatusContinue, GroupsSelectStatusContinueFallback },
        { GroupsSelectStatusBackLink, GroupsSelectStatusBackLinkFallback },
        { GroupsUpdateStatusSuccessPanelText, GroupsUpdateStatusSuccessPanelTextFallback },
    };

    internal static class VariableNames
    {
        public const string Standard = "standard";
        public const string Topic = "topic";
        public const string DateUpdated = "dateUpdated";
        public const string DateCompleted = "dateCompleted";
        public const string Position = "position";
        public const string TotalRecsForTopic = "totalRecsForTopic";
        public const string RecStatus = "recStatus";
        public const string Establishment = "establishment";
        public const string Answer = "answer";
        public const string Count = "count";
        public const string Total = "total";
        public const string ContactLink = "contactLink";
        public const string EstablishmentName = "establishmentName";
        public const string Category = "category";
        public const string SchoolCount = "schoolCount";
        public const string Link = "link";
    }

    public static readonly IReadOnlyDictionary<string, List<string>> Variables = new Dictionary<
        string,
        List<string>
    >
    {
        { LandingPagePrintLink, [VariableNames.Standard] },
        { LandingPageInsetIntroNotStarted, [VariableNames.Standard] },
        { LandingPageInsetIntroContinue, [VariableNames.Standard] },
        { LandingPageTopicLinkNotStarted, [VariableNames.Topic] },
        {
            LandingPageTopicIntroContinue,
            [VariableNames.DateUpdated, VariableNames.EstablishmentName]
        },
        { LandingPageTopicIntroContinueNoEstablishment, [VariableNames.DateUpdated] },
        { LandingPageTopicLinkContinue, [VariableNames.Topic] },
        {
            LandingPageTopicIntroCompleted,
            [VariableNames.Topic, VariableNames.DateCompleted, VariableNames.EstablishmentName]
        },
        {
            LandingPageTopicIntroCompletedNoEstablishment,
            [VariableNames.Topic, VariableNames.DateCompleted]
        },
        { LandingPageTopicLinkCompleted, [VariableNames.Topic] },
        { LandingPageSuccessPanelHeader, [VariableNames.Topic] },
        { SingleRecommendationPrintAllLink, [VariableNames.Topic] },
        { SingleRecommendationSuccessHeader, [VariableNames.RecStatus] },
        { SingleRecommendationPosition, [VariableNames.Position, VariableNames.TotalRecsForTopic] },
        {
            SingleRecommendationHistoryInitial,
            [VariableNames.RecStatus, VariableNames.Establishment]
        },
        { SingleRecommendationHistoryAnswer, [VariableNames.Answer] },
        { SingleRecommendationHistoryChange, [VariableNames.RecStatus] },
        { SingleRecommendationHistoryReason, [VariableNames.RecStatus] },
        { ViewAnswersIntroText, [VariableNames.DateCompleted] },
        {
            ContinueIntroText,
            [
                VariableNames.EstablishmentName,
                VariableNames.DateUpdated,
                VariableNames.Count,
                VariableNames.Total,
            ]
        },
        { CategoryPrintSectionInProgress, [VariableNames.DateUpdated] },
        { CategoryPrintSectionCompleted, [VariableNames.Topic, VariableNames.DateCompleted] },
        { GroupsSelectRecommendationCount, [VariableNames.Count, VariableNames.Total] },
        { GroupsSelectContactUs, [VariableNames.ContactLink] },
        { SchoolSummarySuccessBody, [VariableNames.Topic] },
        { SchoolSummaryRecLink, [VariableNames.Topic] },
        { SummaryRecBody, [VariableNames.Category] },
        { MatSummarySuccessBody, [VariableNames.Topic, VariableNames.SchoolCount] },
        { MatSummaryRecLinkIntro, [VariableNames.Topic] },
        { MatSummarySubmitAnotherBody, [VariableNames.Link] },
        { GroupsSelectSchoolsToAssessBackLink, [VariableNames.Topic] },
        { GroupsSelectSchoolsToAssessSchoolHint, [VariableNames.DateUpdated] },
        { MatLandingPageTopicOutstandingCount, [VariableNames.SchoolCount] },
        { MatLandingPageTopicSubmitLink, [VariableNames.Topic] },
        { MatLandingPageTopicStartLink, [VariableNames.Topic] },
        { GroupsSelectSchoolsToUpdateStatusHelpText, [VariableNames.Topic] },
        { GroupsUpdateStatusSelectedSchoolsText, [VariableNames.SchoolCount] },
        { GroupsSelectStatusPreContinueButtonText, [VariableNames.SchoolCount] },
        { GroupsUpdateStatusSuccessPanelText, [VariableNames.SchoolCount] },
    };
}
