// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class PublishAppInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denied details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Specifies whether retries are allowed.</para>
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
        /// <para>dewuApp</para>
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
        /// <para>The dynamic message. This parameter is not used and can be ignored.</para>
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
        public PublishAppInstanceResponseBodyModule Module { get; set; }
        public class PublishAppInstanceResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The SHA-256 digest of the build artifact for this release. The value starts with sha256:.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("ArtifactDigest")]
            [Validation(Required=false)]
            public string ArtifactDigest { get; set; }

            /// <summary>
            /// <para>The audit order ID returned after WeChat accepts the submission for this candidate. This field is returned as a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("AuditId")]
            [Validation(Required=false)]
            public string AuditId { get; set; }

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
            /// <para>The current status of the candidate version. PENDING_CONFIRMATION indicates that the version is prepared and pending user confirmation.</para>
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
            /// <para>The WeChat mini program AppID bound to this release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wx0000000000000000</para>
            /// </summary>
            [NameInMap("PlatformAppid")]
            [Validation(Required=false)]
            public string PlatformAppid { get; set; }

            /// <summary>
            /// <para>The plugin declaration fingerprint of this candidate, used to verify whether the declarations remain consistent upon confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc</para>
            /// </summary>
            [NameInMap("PluginDeclarationHash")]
            [Validation(Required=false)]
            public string PluginDeclarationHash { get; set; }

            /// <summary>
            /// <para>The plugin declaration detection status of this artifact. NO_PLUGINS_CONFIRMED indicates that the detection is complete and no plugin declarations are found.</para>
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
            /// <para>The version check value of the current privacy statement, used to verify whether the corresponding privacy statement has changed upon confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb</para>
            /// </summary>
            [NameInMap("PrivacyRevision")]
            [Validation(Required=false)]
            public string PrivacyRevision { get; set; }

            /// <summary>
            /// <para>The publish environment. PREVIEW indicates the WeChat trial version, and PROD indicates the official release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROD</para>
            /// </summary>
            [NameInMap("PublishEnv")]
            [Validation(Required=false)]
            public string PublishEnv { get; set; }

            /// <summary>
            /// <para>The version number used for this publish task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1.0.0</para>
            /// </summary>
            [NameInMap("PublishNumber")]
            [Validation(Required=false)]
            public string PublishNumber { get; set; }

            /// <summary>
            /// <para>The publish order ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>231</para>
            /// </summary>
            [NameInMap("PublishOrderId")]
            [Validation(Required=false)]
            public long? PublishOrderId { get; set; }

            /// <summary>
            /// <para>The readback status of the WeChat privacy statement. READY indicates that the readback is ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ReadbackStatus")]
            [Validation(Required=false)]
            public string ReadbackStatus { get; set; }

            /// <summary>
            /// <para>The processing status of the submission intent. SUBMITTED indicates that WeChat has accepted the submission for review.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBMITTED</para>
            /// </summary>
            [NameInMap("SubmitIntentStatus")]
            [Validation(Required=false)]
            public string SubmitIntentStatus { get; set; }

            /// <summary>
            /// <para>The last update time of the publish status, in UNIX timestamp format and measured in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795363200000</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public long? UpdatedAt { get; set; }

            /// <summary>
            /// <para>The sequence number of uploads for the same WeChat mini program, used to verify the upload corresponding to this candidate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("UploadSequence")]
            [Validation(Required=false)]
            public long? UploadSequence { get; set; }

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
