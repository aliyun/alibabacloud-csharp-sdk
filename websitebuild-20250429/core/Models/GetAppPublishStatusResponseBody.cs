// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetAppPublishStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed reasons for access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Indicates whether retries are allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>or</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ERROR-oo1</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM_ERROR</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The returned error parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetAppPublishStatusResponseBodyModule Module { get; set; }
        public class GetAppPublishStatusResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The SHA-256 digest of the build artifact for this build. The value starts with sha256:.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("ArtifactDigest")]
            [Validation(Required=false)]
            public string ArtifactDigest { get; set; }

            /// <summary>
            /// <para>The review order number returned after WeChat accepts the review submission for this candidate. This field is returned as a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("AuditId")]
            [Validation(Required=false)]
            public string AuditId { get; set; }

            /// <summary>
            /// <para>The ID of the binding record generated after the server associates the upload ticket with the artifact.</para>
            /// 
            /// <b>Example:</b>
            /// <para>bind-123e4567-e89b-42d3-a456-426614174000</para>
            /// </summary>
            [NameInMap("BindingId")]
            [Validation(Required=false)]
            public string BindingId { get; set; }

            /// <summary>
            /// <para>Specifies whether quick rollback is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CanQuickRevert")]
            [Validation(Required=false)]
            public string CanQuickRevert { get; set; }

            /// <summary>
            /// <para>The candidate version ID of the WeChat mini program bound to the publishing order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cand-123e4567-e89b-42d3-a456-426614174000</para>
            /// </summary>
            [NameInMap("CandidateId")]
            [Validation(Required=false)]
            public string CandidateId { get; set; }

            /// <summary>
            /// <para>The current status of the candidate version. A value of PENDING_CONFIRMATION indicates that the version is ready and pending user confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING_CONFIRMATION</para>
            /// </summary>
            [NameInMap("CandidateStatus")]
            [Validation(Required=false)]
            public string CandidateStatus { get; set; }

            /// <summary>
            /// <para>The Git commit hash used for this build.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0123456789abcdef0123456789abcdef01234567</para>
            /// </summary>
            [NameInMap("CommitHash")]
            [Validation(Required=false)]
            public string CommitHash { get; set; }

            /// <summary>
            /// <para>The current step number of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRE_CHECK</para>
            /// </summary>
            [NameInMap("CurrentStep")]
            [Validation(Required=false)]
            public string CurrentStep { get; set; }

            /// <summary>
            /// <para>The code of the current publishing step.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INIT</para>
            /// </summary>
            [NameInMap("CurrentStepCode")]
            [Validation(Required=false)]
            public string CurrentStepCode { get; set; }

            /// <summary>
            /// <para>The deployment channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PC,WEAPP</para>
            /// </summary>
            [NameInMap("DeployChannel")]
            [Validation(Required=false)]
            public string DeployChannel { get; set; }

            /// <summary>
            /// <para>The application description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/bak-&gt;serverless.handler(2020091300200279)</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The publishing process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc</para>
            /// </summary>
            [NameInMap("ErrorStep")]
            [Validation(Required=false)]
            public string ErrorStep { get; set; }

            /// <summary>
            /// <para>The code of the publishing step where the error occurred.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BUILDING</para>
            /// </summary>
            [NameInMap("ErrorStepCode")]
            [Validation(Required=false)]
            public string ErrorStepCode { get; set; }

            /// <summary>
            /// <para>Indicates whether the task is completed.</para>
            /// </summary>
            [NameInMap("IsFinish")]
            [Validation(Required=false)]
            public bool? IsFinish { get; set; }

            /// <summary>
            /// <para>Indicates whether the call is successful. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>true</c>: The call is successful.</para>
            /// </description></item>
            /// <item><description><para><c>false</c>: The call failed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("IsSuccess")]
            [Validation(Required=false)]
            public bool? IsSuccess { get; set; }

            /// <summary>
            /// <para>The additional information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>common notify successfully.</para>
            /// </summary>
            [NameInMap("Msg")]
            [Validation(Required=false)]
            public string Msg { get; set; }

            /// <summary>
            /// <para>The sort order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESC</para>
            /// </summary>
            [NameInMap("OrderType")]
            [Validation(Required=false)]
            public string OrderType { get; set; }

            /// <summary>
            /// <para>The code of the publishing order type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEPLOY</para>
            /// </summary>
            [NameInMap("OrderTypeCode")]
            [Validation(Required=false)]
            public string OrderTypeCode { get; set; }

            /// <summary>
            /// <para>The task completion percentage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Percent")]
            [Validation(Required=false)]
            public int? Percent { get; set; }

            /// <summary>
            /// <para>The AppID of the WeChat mini program bound to this release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wx0000000000000000</para>
            /// </summary>
            [NameInMap("PlatformAppid")]
            [Validation(Required=false)]
            public string PlatformAppid { get; set; }

            /// <summary>
            /// <para>The plugin declaration fingerprint of this candidate, used to verify whether the declaration remains consistent upon confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc</para>
            /// </summary>
            [NameInMap("PluginDeclarationHash")]
            [Validation(Required=false)]
            public string PluginDeclarationHash { get; set; }

            /// <summary>
            /// <para>The plugin declaration detection state of this artifact. A value of NO_PLUGINS_CONFIRMED indicates that the detection is completed and no plugin declarations are found.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NO_PLUGINS_CONFIRMED</para>
            /// </summary>
            [NameInMap("PluginState")]
            [Validation(Required=false)]
            public string PluginState { get; set; }

            /// <summary>
            /// <para>The ID of the privacy statement draft associated with the current candidate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>draft-123e4567-e89b-42d3-a456-426614174000</para>
            /// </summary>
            [NameInMap("PrivacyDraftId")]
            [Validation(Required=false)]
            public string PrivacyDraftId { get; set; }

            /// <summary>
            /// <para>The version check value of the current privacy statement, used to check whether the corresponding privacy statement has changed upon confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb</para>
            /// </summary>
            [NameInMap("PrivacyRevision")]
            [Validation(Required=false)]
            public string PrivacyRevision { get; set; }

            /// <summary>
            /// <para>The structured diagnostics of the publishing process. This field is a JSON string and can be used to display categorized faults and corresponding actions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;schema&quot;:&quot;wxz.weapp-diagnostic/v1&quot;,&quot;stage&quot;:&quot;WECHAT_UPLOAD&quot;,&quot;reason&quot;:&quot;UPLOAD_UNKNOWN&quot;,&quot;action&quot;:&quot;CHECK_STATUS&quot;,&quot;title&quot;:&quot;Upload result pending verification&quot;,&quot;summary&quot;:&quot;Query the status of the original publishing order first.&quot;}</para>
            /// </summary>
            [NameInMap("PublishDiagnostics")]
            [Validation(Required=false)]
            public string PublishDiagnostics { get; set; }

            /// <summary>
            /// <para>The publishing purpose. A value of PREVIEW indicates the WeChat trial version, and PROD indicates the official release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROD</para>
            /// </summary>
            [NameInMap("PublishEnv")]
            [Validation(Required=false)]
            public string PublishEnv { get; set; }

            /// <summary>
            /// <para>The publishing number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("PublishNumber")]
            [Validation(Required=false)]
            public string PublishNumber { get; set; }

            /// <summary>
            /// <para>The publishing order number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("PublishOrderId")]
            [Validation(Required=false)]
            public long? PublishOrderId { get; set; }

            /// <summary>
            /// <para>The scheduled publishing time in UTC format yyyy-MM-dd&quot;T&quot;HH:mm:ss.SSS&quot;Z&quot;.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ss.SSSZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>123123</para>
            /// </summary>
            [NameInMap("PublishTime")]
            [Validation(Required=false)]
            public string PublishTime { get; set; }

            /// <summary>
            /// <para>The readback state of the WeChat privacy statement. A value of READY indicates that the readback is ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ReadbackStatus")]
            [Validation(Required=false)]
            public string ReadbackStatus { get; set; }

            /// <summary>
            /// <para>The site ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>865181640657408</para>
            /// </summary>
            [NameInMap("SiteId")]
            [Validation(Required=false)]
            public string SiteId { get; set; }

            /// <summary>
            /// <para>The list of publishing step codes.</para>
            /// </summary>
            [NameInMap("StepCodes")]
            [Validation(Required=false)]
            public List<string> StepCodes { get; set; }

            /// <summary>
            /// <para>The error level. Valid values: FATAL, ERROR, WARNING, and CRITICAL.</para>
            /// </summary>
            [NameInMap("Steps")]
            [Validation(Required=false)]
            public List<string> Steps { get; set; }

            /// <summary>
            /// <para>The publishing subchannel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wx0123456789abcdef</para>
            /// </summary>
            [NameInMap("Subchannel")]
            [Validation(Required=false)]
            public string Subchannel { get; set; }

            /// <summary>
            /// <para>The processing state of the review submission intent. A value of SUBMITTED indicates that WeChat has accepted the review submission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBMITTED</para>
            /// </summary>
            [NameInMap("SubmitIntentStatus")]
            [Validation(Required=false)]
            public string SubmitIntentStatus { get; set; }

            /// <summary>
            /// <para>The last update time of the publishing status, in Unix timestamp format and measured in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795363200000</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public long? UpdatedAt { get; set; }

            /// <summary>
            /// <para>The ID of the attempt record used to distinguish different upload executions under the same candidate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>attempt-123e4567-e89b-42d3-a456-426614174000</para>
            /// </summary>
            [NameInMap("UploadAttemptId")]
            [Validation(Required=false)]
            public string UploadAttemptId { get; set; }

            /// <summary>
            /// <para>The upload lease state for this upload. A value of RELEASED indicates that the lease is released.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RELEASED</para>
            /// </summary>
            [NameInMap("UploadLeaseState")]
            [Validation(Required=false)]
            public string UploadLeaseState { get; set; }

            /// <summary>
            /// <para>The sequence number of the upload for the same WeChat mini program, used to verify the upload corresponding to this candidate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("UploadSequence")]
            [Validation(Required=false)]
            public long? UploadSequence { get; set; }

            /// <summary>
            /// <para>The processing state of the upload ticket for this upload. A value of UPLOADED indicates that the upload corresponding to this ticket is confirmed as completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPLOADED</para>
            /// </summary>
            [NameInMap("UploadTicketState")]
            [Validation(Required=false)]
            public string UploadTicketState { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The exception message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System exception</para>
        /// </summary>
        [NameInMap("RootErrorMsg")]
        [Validation(Required=false)]
        public string RootErrorMsg { get; set; }

        /// <summary>
        /// <para>The reserved parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
