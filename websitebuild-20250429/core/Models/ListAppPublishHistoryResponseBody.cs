// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ListAppPublishHistoryResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed reason for the access denial.</para>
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
        /// <para>The name of the frontend application.</para>
        /// 
        /// <b>Example:</b>
        /// <para>spring-cloud-b</para>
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
        /// <para>The dynamic message. This parameter is currently unused and can be ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The error parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The number of results to return per query. Valid values: 10 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The data table module.</para>
        /// <list type="bullet">
        /// <item><description><para>ABTest: experiment data table</para>
        /// </description></item>
        /// <item><description><para>ExperimentTool: experiment tool table</para>
        /// </description></item>
        /// <item><description><para>DataDiagnosis: data diagnostics</para>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public ListAppPublishHistoryResponseBodyModule Module { get; set; }
        public class ListAppPublishHistoryResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The ID of the current publish order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("CurrentPublishOrderId")]
            [Validation(Required=false)]
            public long? CurrentPublishOrderId { get; set; }

            /// <summary>
            /// <para>Indicates whether to display the history of applying alert templates to application groups. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>true: Display.</para>
            /// </description></item>
            /// <item><description><para>false: Do not display. This is the default value.</para>
            /// </description></item>
            /// </list>
            /// </summary>
            [NameInMap("History")]
            [Validation(Required=false)]
            public List<ListAppPublishHistoryResponseBodyModuleHistory> History { get; set; }
            public class ListAppPublishHistoryResponseBodyModuleHistory : TeaModel {
                /// <summary>
                /// <para>The SHA-256 digest of the build artifact, starting with sha256:.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
                /// </summary>
                [NameInMap("ArtifactDigest")]
                [Validation(Required=false)]
                public string ArtifactDigest { get; set; }

                /// <summary>
                /// <para>The review order ID returned after WeChat accepts the review submission for the candidate. This field is returned as a string.</para>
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
                /// <para>Indicates whether quick rollback is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CanQuickRevert")]
                [Validation(Required=false)]
                public string CanQuickRevert { get; set; }

                /// <summary>
                /// <para>The ID of the WeChat mini program candidate version bound to the publish order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cand-123e4567-e89b-42d3-a456-426614174000</para>
                /// </summary>
                [NameInMap("CandidateId")]
                [Validation(Required=false)]
                public string CandidateId { get; set; }

                /// <summary>
                /// <para>The current status of the candidate version. A value of PENDING_CONFIRMATION indicates that the version is prepared and pending user confirmation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PENDING_CONFIRMATION</para>
                /// </summary>
                [NameInMap("CandidateStatus")]
                [Validation(Required=false)]
                public string CandidateStatus { get; set; }

                /// <summary>
                /// <para>The hash value of the code commit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>890243d5977e74d80eebd4734f7b05f626f84cb1</para>
                /// </summary>
                [NameInMap("CommitHash")]
                [Validation(Required=false)]
                public string CommitHash { get; set; }

                /// <summary>
                /// <para>The current step number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PRE_CHECK</para>
                /// </summary>
                [NameInMap("CurrentStep")]
                [Validation(Required=false)]
                public string CurrentStep { get; set; }

                /// <summary>
                /// <para>The code of the current publish step.</para>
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
                /// <para>PC</para>
                /// </summary>
                [NameInMap("DeployChannel")]
                [Validation(Required=false)]
                public string DeployChannel { get; set; }

                /// <summary>
                /// <para>The application description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PSKB</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The publish process.</para>
                /// 
                /// <b>Example:</b>
                /// <para>error</para>
                /// </summary>
                [NameInMap("ErrorStep")]
                [Validation(Required=false)]
                public string ErrorStep { get; set; }

                /// <summary>
                /// <para>The code of the publish step where the error occurred.</para>
                /// 
                /// <b>Example:</b>
                /// <para>BUILDING</para>
                /// </summary>
                [NameInMap("ErrorStepCode")]
                [Validation(Required=false)]
                public string ErrorStepCode { get; set; }

                /// <summary>
                /// <para>Indicates whether the operation is completed.</para>
                /// </summary>
                [NameInMap("IsFinish")]
                [Validation(Required=false)]
                public bool? IsFinish { get; set; }

                /// <summary>
                /// <para>Indicates whether the resource allocation for the financial unit is successful. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: The allocation is successful.</description></item>
                /// <item><description>false: The allocation fails.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>True</para>
                /// </summary>
                [NameInMap("IsSuccess")]
                [Validation(Required=false)]
                public bool? IsSuccess { get; set; }

                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUCCESS</para>
                /// </summary>
                [NameInMap("Msg")]
                [Validation(Required=false)]
                public string Msg { get; set; }

                /// <summary>
                /// <para>The sort type, such as ASC or DESC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DESC</para>
                /// </summary>
                [NameInMap("OrderType")]
                [Validation(Required=false)]
                public string OrderType { get; set; }

                /// <summary>
                /// <para>The code of the publish order type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DEPLOY</para>
                /// </summary>
                [NameInMap("OrderTypeCode")]
                [Validation(Required=false)]
                public string OrderTypeCode { get; set; }

                /// <summary>
                /// <para>The transcoding progress.</para>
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
                /// <para>The plugin declaration fingerprint of the candidate, used to verify whether the declaration remains consistent upon confirmation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc</para>
                /// </summary>
                [NameInMap("PluginDeclarationHash")]
                [Validation(Required=false)]
                public string PluginDeclarationHash { get; set; }

                /// <summary>
                /// <para>The plugin declaration detection status of the artifact. A value of NO_PLUGINS_CONFIRMED indicates that the detection is completed and no plugin declarations are found.</para>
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
                /// <para>The structured diagnostics of the publish process. This field is a JSON string and can be used to display categorized faults and corresponding actions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;schema&quot;:&quot;wxz.weapp-diagnostic/v1&quot;,&quot;stage&quot;:&quot;WECHAT_UPLOAD&quot;,&quot;reason&quot;:&quot;UPLOAD_UNKNOWN&quot;,&quot;action&quot;:&quot;CHECK_STATUS&quot;,&quot;title&quot;:&quot;Upload result pending verification&quot;,&quot;summary&quot;:&quot;Query the status of the original publish order first.&quot;}</para>
                /// </summary>
                [NameInMap("PublishDiagnostics")]
                [Validation(Required=false)]
                public string PublishDiagnostics { get; set; }

                /// <summary>
                /// <para>The publish purpose. A value of PREVIEW indicates the WeChat trial version, and PROD indicates the official release.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PROD</para>
                /// </summary>
                [NameInMap("PublishEnv")]
                [Validation(Required=false)]
                public string PublishEnv { get; set; }

                /// <summary>
                /// <para>The publish number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("PublishNumber")]
                [Validation(Required=false)]
                public string PublishNumber { get; set; }

                /// <summary>
                /// <para>The publish order ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("PublishOrderId")]
                [Validation(Required=false)]
                public long? PublishOrderId { get; set; }

                /// <summary>
                /// <para>The publish time, in the UTC format yyyy-MM-dd&quot;T&quot;HH:mm:ss.SSS&quot;Z&quot;.</para>
                /// <para>Use the UTC time format: yyyy-MM-ddTHH:mm:ss.SSSZ</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026</para>
                /// </summary>
                [NameInMap("PublishTime")]
                [Validation(Required=false)]
                public string PublishTime { get; set; }

                /// <summary>
                /// <para>The readback status of the WeChat privacy statement. A value of READY indicates that the readback is ready.</para>
                /// 
                /// <b>Example:</b>
                /// <para>READY</para>
                /// </summary>
                [NameInMap("ReadbackStatus")]
                [Validation(Required=false)]
                public string ReadbackStatus { get; set; }

                /// <summary>
                /// <para>The list of publish step codes.</para>
                /// </summary>
                [NameInMap("StepCodes")]
                [Validation(Required=false)]
                public List<string> StepCodes { get; set; }

                /// <summary>
                /// <para>The specific configurations of the component.</para>
                /// </summary>
                [NameInMap("Steps")]
                [Validation(Required=false)]
                public List<string> Steps { get; set; }

                /// <summary>
                /// <para>The publish subchannel.</para>
                /// 
                /// <b>Example:</b>
                /// <para>wx0123456789abcdef</para>
                /// </summary>
                [NameInMap("Subchannel")]
                [Validation(Required=false)]
                public string Subchannel { get; set; }

                /// <summary>
                /// <para>The processing status of the review submission intent. A value of SUBMITTED indicates that WeChat has accepted the review submission.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SUBMITTED</para>
                /// </summary>
                [NameInMap("SubmitIntentStatus")]
                [Validation(Required=false)]
                public string SubmitIntentStatus { get; set; }

                /// <summary>
                /// <para>The latest update time of the publish status, in the Unix timestamp format in milliseconds.</para>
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
                /// <para>The sequence number of the upload for the same WeChat mini program, used to verify the upload corresponding to the candidate.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("UploadSequence")]
                [Validation(Required=false)]
                public long? UploadSequence { get; set; }

                /// <summary>
                /// <para>The processing status of the upload ticket for this upload. A value of UPLOADED indicates that the upload corresponding to the ticket is confirmed as completed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>UPLOADED</para>
                /// </summary>
                [NameInMap("UploadTicketState")]
                [Validation(Required=false)]
                public string UploadTicketState { get; set; }

            }

            /// <summary>
            /// <para>The page number. Default value: 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNum")]
            [Validation(Required=false)]
            public int? PageNum { get; set; }

            /// <summary>
            /// <para>The page size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The token used to start the next query. This parameter is empty if no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0l45bkwM022Dt+rOvPi/oQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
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
