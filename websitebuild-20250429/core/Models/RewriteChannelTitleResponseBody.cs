// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class RewriteChannelTitleResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Indicates whether a retry is allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The app name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ish-intelligence-store-platform-admin-web</para>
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
        /// <para>The dynamic error message, which is used to replace the <c>%s</c> in the error message of the <b>ErrMessage</b> response parameter.</para>
        /// <remarks>
        /// <para>If <b>ErrMessage</b> returns <b>The Value of Input Parameter %s is not valid</b> and <b>DynamicMessage</b> returns <b>DtsJobId</b>, it indicates that the value of the <b>DtsJobId</b> request parameter is invalid.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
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
        /// <para>Indicates whether the move operation was successful.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public RewriteChannelTitleResponseBodyModule Module { get; set; }
        public class RewriteChannelTitleResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The AI adaptation status. Valid values: NONE, ADAPTING, DONE, and FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DONE</para>
            /// </summary>
            [NameInMap("AdaptStatus")]
            [Validation(Required=false)]
            public string AdaptStatus { get; set; }

            /// <summary>
            /// <para>The adapted content for the channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Introduces the main features and usage of the website</para>
            /// </summary>
            [NameInMap("AdaptedContent")]
            [Validation(Required=false)]
            public string AdaptedContent { get; set; }

            /// <summary>
            /// <para>The adapted title for the channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Website features and user guide</para>
            /// </summary>
            [NameInMap("AdaptedTitle")]
            [Validation(Required=false)]
            public string AdaptedTitle { get; set; }

            /// <summary>
            /// <para>The channel enumeration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WECHAT</para>
            /// </summary>
            [NameInMap("Channel")]
            [Validation(Required=false)]
            public string Channel { get; set; }

            /// <summary>
            /// <para>The snapshot of the publishing account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>social-account-demo-001</para>
            /// </summary>
            [NameInMap("ChannelAccount")]
            [Validation(Required=false)]
            public string ChannelAccount { get; set; }

            /// <summary>
            /// <para>The display name of the publishing account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample publishing account</para>
            /// </summary>
            [NameInMap("ChannelAccountName")]
            [Validation(Required=false)]
            public string ChannelAccountName { get; set; }

            /// <summary>
            /// <para>The display name of the channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sipmplm</para>
            /// </summary>
            [NameInMap("ChannelName")]
            [Validation(Required=false)]
            public string ChannelName { get; set; }

            /// <summary>
            /// <para>The channel type. Valid values: DOMESTIC, OVERSEA, and INTERNAL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wechat</para>
            /// </summary>
            [NameInMap("ChannelType")]
            [Validation(Required=false)]
            public string ChannelType { get; set; }

            /// <summary>
            /// <para>The list of cover images for the channel.</para>
            /// </summary>
            [NameInMap("CoverImages")]
            [Validation(Required=false)]
            public List<RewriteChannelTitleResponseBodyModuleCoverImages> CoverImages { get; set; }
            public class RewriteChannelTitleResponseBodyModuleCoverImages : TeaModel {
                /// <summary>
                /// <para>The file ID in the material center.</para>
                /// 
                /// <b>Example:</b>
                /// <para>material-file-demo-001</para>
                /// </summary>
                [NameInMap("MaterialFileId")]
                [Validation(Required=false)]
                public string MaterialFileId { get; set; }

                /// <summary>
                /// <para>The CDN URL of the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://embedding-pic.oss-cn-beijing-internal.aliyuncs.com/30516570">https://embedding-pic.oss-cn-beijing-internal.aliyuncs.com/30516570</a></para>
                /// </summary>
                [NameInMap("OssUrl")]
                [Validation(Required=false)]
                public string OssUrl { get; set; }

                /// <summary>
                /// <para>The sort order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SortOrder")]
                [Validation(Required=false)]
                public int? SortOrder { get; set; }

            }

            /// <summary>
            /// <para>The channel draft ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>draft-789</para>
            /// </summary>
            [NameInMap("DraftId")]
            [Validation(Required=false)]
            public string DraftId { get; set; }

            /// <summary>
            /// <para>The version of the current website draft. This value is empty or 0 for legacy batches.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DraftVersion")]
            [Validation(Required=false)]
            public long? DraftVersion { get; set; }

            /// <summary>
            /// <para>The ID returned by the platform.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a2b36d4b1dab614623187f01f01d138e809d</para>
            /// </summary>
            [NameInMap("ExternalId")]
            [Validation(Required=false)]
            public string ExternalId { get; set; }

            /// <summary>
            /// <para>The redirect URL of the platform.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://net-video.mistong.com:10160/api/preview/video/2025/11/03/53a90dd9bdfa44bda53aa2534bb8f463_20251103100032.mp4">https://net-video.mistong.com:10160/api/preview/video/2025/11/03/53a90dd9bdfa44bda53aa2534bb8f463_20251103100032.mp4</a></para>
            /// </summary>
            [NameInMap("ExternalUrl")]
            [Validation(Required=false)]
            public string ExternalUrl { get; set; }

            /// <summary>
            /// <para>The reason for the failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid parameter</para>
            /// </summary>
            [NameInMap("FailReason")]
            [Validation(Required=false)]
            public string FailReason { get; set; }

            /// <summary>
            /// <para>The JSON string of channel-specific publishing fields.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("PublishConfig")]
            [Validation(Required=false)]
            public string PublishConfig { get; set; }

            /// <summary>
            /// <para>The publishing time. The value is a millisecond timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767225600000</para>
            /// </summary>
            [NameInMap("PublishedAt")]
            [Validation(Required=false)]
            public long? PublishedAt { get; set; }

            /// <summary>
            /// <para>The status. Valid values: EDITING, PUBLISHING, SUCCESS, and FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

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
        /// <para>Indicates whether the request is processed synchronously.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
