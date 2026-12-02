// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSAssetDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information returned when access is denied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code. OK indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryRCSAssetDetailResponseBodyData Data { get; set; }
        public class QueryRCSAssetDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The asset code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ASSET_1721932656000a1b2c3</para>
            /// </summary>
            [NameInMap("AssetCode")]
            [Validation(Required=false)]
            public string AssetCode { get; set; }

            /// <summary>
            /// <para>The asset file size, in kB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("AssetFileSize")]
            [Validation(Required=false)]
            public long? AssetFileSize { get; set; }

            /// <summary>
            /// <para>The asset file type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Image.</description></item>
            /// <item><description><b>2</b>: Audio.</description></item>
            /// <item><description><b>3</b>: Video.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AssetFileType")]
            [Validation(Required=false)]
            public long? AssetFileType { get; set; }

            /// <summary>
            /// <para>The downloadable OSS URL of the asset file, which includes a signature and an expiration time.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://oss.example.com/asset.jpg">https://oss.example.com/asset.jpg</a></para>
            /// </summary>
            [NameInMap("AssetFileUrl")]
            [Validation(Required=false)]
            public string AssetFileUrl { get; set; }

            /// <summary>
            /// <para>The list of review statuses aggregated by carrier and product type.</para>
            /// </summary>
            [NameInMap("AuditStatusList")]
            [Validation(Required=false)]
            public List<QueryRCSAssetDetailResponseBodyDataAuditStatusList> AuditStatusList { get; set; }
            public class QueryRCSAssetDetailResponseBodyDataAuditStatusList : TeaModel {
                /// <summary>
                /// <para>The review failure information. This parameter has a value only when auditStatus is 2.</para>
                /// </summary>
                [NameInMap("AuditFailInfo")]
                [Validation(Required=false)]
                public QueryRCSAssetDetailResponseBodyDataAuditStatusListAuditFailInfo AuditFailInfo { get; set; }
                public class QueryRCSAssetDetailResponseBodyDataAuditStatusListAuditFailInfo : TeaModel {
                    /// <summary>
                    /// <para>The review failure reason for the asset file.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Image resolution is too low</para>
                    /// </summary>
                    [NameInMap("AssetFileAuditFailReason")]
                    [Validation(Required=false)]
                    public string AssetFileAuditFailReason { get; set; }

                    /// <summary>
                    /// <para>The review failure reason for the thumbnail file.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Thumbnail format is not supported</para>
                    /// </summary>
                    [NameInMap("ThumbnailFileAuditFailReason")]
                    [Validation(Required=false)]
                    public string ThumbnailFileAuditFailReason { get; set; }

                }

                /// <summary>
                /// <para>The aggregated review status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Under review.</description></item>
                /// <item><description><b>1</b>: Approved.</description></item>
                /// <item><description><b>2</b>: Rejected.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AuditStatus")]
                [Validation(Required=false)]
                public long? AuditStatus { get; set; }

                /// <summary>
                /// <para>The product type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>10</b>: 5G notification.</description></item>
                /// <item><description><b>11</b>: 5G marketing.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("BizProductType")]
                [Validation(Required=false)]
                public long? BizProductType { get; set; }

                /// <summary>
                /// <para>The carrier. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>1</b>: China Mobile.</description></item>
                /// <item><description><b>2</b>: China Unicom.</description></item>
                /// <item><description><b>3</b>: China Telecom.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Carrier")]
                [Validation(Required=false)]
                public long? Carrier { get; set; }

            }

            /// <summary>
            /// <para>The expiration status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Not expired.</description></item>
            /// <item><description><b>1</b>: Expired.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ExpireStatus")]
            [Validation(Required=false)]
            public long? ExpireStatus { get; set; }

            /// <summary>
            /// <para>The downloadable OSS URL of the thumbnail file, which includes a signature and an expiration time.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://oss.example.com/thumb.jpg">https://oss.example.com/thumb.jpg</a></para>
            /// </summary>
            [NameInMap("ThumbnailFileUrl")]
            [Validation(Required=false)]
            public string ThumbnailFileUrl { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A90E4451-FED7-49D2-87C8-00700A8C4D0D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The call was successful.</description></item>
        /// <item><description><b>false</b>: The call failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
