// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class QueryInspirationConsumeRecordsResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed reason why access is denied.</para>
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
        /// <para>The name of the application to query.</para>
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
        /// <para>The dynamic message. This field is not in use and can be ignored.</para>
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
        /// <para>Indicates whether the deletion was successful.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public QueryInspirationConsumeRecordsResponseBodyModule Module { get; set; }
        public class QueryInspirationConsumeRecordsResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPageNum")]
            [Validation(Required=false)]
            public int? CurrentPageNum { get; set; }

            /// <summary>
            /// <para>The request result.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<QueryInspirationConsumeRecordsResponseBodyModuleData> Data { get; set; }
            public class QueryInspirationConsumeRecordsResponseBodyModuleData : TeaModel {
                /// <summary>
                /// <para>The amount of consumed inspiration credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public long? Amount { get; set; }

                /// <summary>
                /// <para>The exact amount of consumed inspiration credits. The value is a string that supports decimal display.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("AmountStr")]
                [Validation(Required=false)]
                public string AmountStr { get; set; }

                /// <summary>
                /// <para>The attribution type. A value of SITE indicates a site, ACCOUNT indicates public consumption of the account, and UNRESOLVED indicates to be verified. This parameter may be empty for legacy records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SITE</para>
                /// </summary>
                [NameInMap("AttributionType")]
                [Validation(Required=false)]
                public string AttributionType { get; set; }

                /// <summary>
                /// <para>The consumption time. The time is in the YYYY-MM-DD HH:mm:ss format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-06-01 12:00:00</para>
                /// </summary>
                [NameInMap("ConsumeTime")]
                [Validation(Required=false)]
                public string ConsumeTime { get; set; }

                /// <summary>
                /// <para>The consumption type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1 conversation turn</para>
                /// </summary>
                [NameInMap("ConsumeType")]
                [Validation(Required=false)]
                public string ConsumeType { get; set; }

                /// <summary>
                /// <para>The extended information in JSON string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;MD5&quot;:&quot;296f6c01e7fea2697ffe1cf41082b774&quot;,&quot;driver&quot;:&quot;vhd&quot;,&quot;flag&quot;:&quot;12845825&quot;,&quot;imds_support&quot;:&quot;v1&quot;,&quot;io_optimized&quot;:true,&quot;nvme_supported&quot;:true,&quot;uefi_preferred&quot;:false}</para>
                /// </summary>
                [NameInMap("MetaData")]
                [Validation(Required=false)]
                public string MetaData { get; set; }

                /// <summary>
                /// <para>The unique identifier of the consumption record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RECORD_1</para>
                /// </summary>
                [NameInMap("RecordKey")]
                [Validation(Required=false)]
                public string RecordKey { get; set; }

                /// <summary>
                /// <para>The name of the consumption scenario, such as AI application development, AI creative image generation, AI video creation, and AI content creation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Home improvement</para>
                /// </summary>
                [NameInMap("SceneName")]
                [Validation(Required=false)]
                public string SceneName { get; set; }

                /// <summary>
                /// <para>The verified site instance ID. This parameter is returned only for site consumption.</para>
                /// 
                /// <b>Example:</b>
                /// <para>WS202612180000000001</para>
                /// </summary>
                [NameInMap("SiteId")]
                [Validation(Required=false)]
                public string SiteId { get; set; }

                /// <summary>
                /// <para>The metering event ID under the same primary payment account. This parameter may be empty for legacy records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iv1:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb</para>
                /// </summary>
                [NameInMap("SourceEventId")]
                [Validation(Required=false)]
                public string SourceEventId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the next feature.</para>
            /// </summary>
            [NameInMap("Next")]
            [Validation(Required=false)]
            public QueryInspirationConsumeRecordsResponseBodyModuleNext Next { get; set; }
            public class QueryInspirationConsumeRecordsResponseBodyModuleNext : TeaModel {
                /// <summary>
                /// <para>The amount of consumed inspiration credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Amount")]
                [Validation(Required=false)]
                public long? Amount { get; set; }

                /// <summary>
                /// <para>The exact amount of consumed inspiration credits. The value is a string that supports decimal display.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("AmountStr")]
                [Validation(Required=false)]
                public string AmountStr { get; set; }

                /// <summary>
                /// <para>The consumption time. The time is in the YYYY-MM-DD HH:mm:ss format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-06-01 12:00:00</para>
                /// </summary>
                [NameInMap("ConsumeTime")]
                [Validation(Required=false)]
                public string ConsumeTime { get; set; }

                /// <summary>
                /// <para>The consumption type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1 conversation turn</para>
                /// </summary>
                [NameInMap("ConsumeType")]
                [Validation(Required=false)]
                public string ConsumeType { get; set; }

                /// <summary>
                /// <para>The extended information in JSON string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;MD5&quot;:&quot;1042e65a2b7cdd3059b6a873ee1a3260&quot;,&quot;driver&quot;:&quot;vhd&quot;,&quot;flag&quot;:&quot;12845825&quot;,&quot;imds_support&quot;:&quot;v1&quot;,&quot;io_optimized&quot;:true,&quot;nvme_supported&quot;:true,&quot;uefi_preferred&quot;:false}</para>
                /// </summary>
                [NameInMap("MetaData")]
                [Validation(Required=false)]
                public string MetaData { get; set; }

                /// <summary>
                /// <para>The name of the consumption scenario, such as AI application development, AI creative image generation, AI video creation, and AI content creation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Home improvement</para>
                /// </summary>
                [NameInMap("SceneName")]
                [Validation(Required=false)]
                public string SceneName { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether a next page exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>False</para>
            /// </summary>
            [NameInMap("NextPage")]
            [Validation(Required=false)]
            public bool? NextPage { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>Indicates whether a previous page exists.</para>
            /// 
            /// <b>Example:</b>
            /// <para>False</para>
            /// </summary>
            [NameInMap("PrePage")]
            [Validation(Required=false)]
            public bool? PrePage { get; set; }

            /// <summary>
            /// <para>In addition to the pagination limit, the server processes a maximum of the latest 1,000 records for the current query. If the number of results exceeds 1,000, <b>ResultLimit</b> is <b>true</b>. In this case, narrow the time range and search again. Otherwise, <b>ResultLimit</b> is <b>false</b>.</para>
            /// </summary>
            [NameInMap("ResultLimit")]
            [Validation(Required=false)]
            public bool? ResultLimit { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalItemNum")]
            [Validation(Required=false)]
            public int? TotalItemNum { get; set; }

            /// <summary>
            /// <para>The total number of pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalPageNum")]
            [Validation(Required=false)]
            public int? TotalPageNum { get; set; }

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
        /// <para>Specifies whether the request is processed synchronously.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
