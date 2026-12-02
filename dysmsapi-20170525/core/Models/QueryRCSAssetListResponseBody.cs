// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSAssetListResponseBody : TeaModel {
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
        /// <para>The paginated response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryRCSAssetListResponseBodyData Data { get; set; }
        public class QueryRCSAssetListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of assets.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<QueryRCSAssetListResponseBodyDataList> List { get; set; }
            public class QueryRCSAssetListResponseBodyDataList : TeaModel {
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
                /// <item><description><b>1</b>: image.</description></item>
                /// <item><description><b>2</b>: audio.</description></item>
                /// <item><description><b>3</b>: video.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AssetFileType")]
                [Validation(Required=false)]
                public long? AssetFileType { get; set; }

                /// <summary>
                /// <para>The downloadable OSS URL of the asset file, which contains a signature and an expiration time.</para>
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
                public List<QueryRCSAssetListResponseBodyDataListAuditStatusList> AuditStatusList { get; set; }
                public class QueryRCSAssetListResponseBodyDataListAuditStatusList : TeaModel {
                    /// <summary>
                    /// <para>The review failure information. This parameter has a value only when auditStatus is 2.</para>
                    /// </summary>
                    [NameInMap("AuditFailInfo")]
                    [Validation(Required=false)]
                    public QueryRCSAssetListResponseBodyDataListAuditStatusListAuditFailInfo AuditFailInfo { get; set; }
                    public class QueryRCSAssetListResponseBodyDataListAuditStatusListAuditFailInfo : TeaModel {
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
                    /// <item><description><b>0</b>: under review.</description></item>
                    /// <item><description><b>1</b>: approved.</description></item>
                    /// <item><description><b>2</b>: rejected.</description></item>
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
                /// <item><description><b>0</b>: not expired.</description></item>
                /// <item><description><b>1</b>: expired.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ExpireStatus")]
                [Validation(Required=false)]
                public long? ExpireStatus { get; set; }

                /// <summary>
                /// <para>The number of days since the asset was last used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("LastUsedDays")]
                [Validation(Required=false)]
                public string LastUsedDays { get; set; }

                /// <summary>
                /// <para>The signature name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Chinese_Signature</para>
                /// </summary>
                [NameInMap("SignName")]
                [Validation(Required=false)]
                public string SignName { get; set; }

                /// <summary>
                /// <para>The downloadable OSS URL of the thumbnail file, which contains a signature and an expiration time.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://oss.example.com/thumb.jpg">https://oss.example.com/thumb.jpg</a></para>
                /// </summary>
                [NameInMap("ThumbnailFileUrl")]
                [Validation(Required=false)]
                public string ThumbnailFileUrl { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public long? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of assets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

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
