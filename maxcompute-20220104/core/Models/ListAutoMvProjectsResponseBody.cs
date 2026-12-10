// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListAutoMvProjectsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of project configurations and the cursor pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListAutoMvProjectsResponseBodyData Data { get; set; }
        public class ListAutoMvProjectsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of automatic materialized view configurations for the projects.</para>
            /// </summary>
            [NameInMap("dataList")]
            [Validation(Required=false)]
            public List<ListAutoMvProjectsResponseBodyDataDataList> DataList { get; set; }
            public class ListAutoMvProjectsResponseBodyDataDataList : TeaModel {
                /// <summary>
                /// <para>Indicates whether automatic materialized views are enabled.</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_project</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The storage quota for automatic materialized views, in GB. A value of -1 indicates that no quota is configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("storageSize")]
                [Validation(Required=false)]
                public long? StorageSize { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Do not rely on this field. This operation does not populate this field.</para>
                /// </summary>
                [NameInMap("systemGrayscale")]
                [Validation(Required=false)]
                [Obsolete]
                public bool? SystemGrayscale { get; set; }

            }

            /// <summary>
            /// <para>The pagination cursor for the next page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_next_marker</para>
            /// </summary>
            [NameInMap("marker")]
            [Validation(Required=false)]
            public string Marker { get; set; }

            /// <summary>
            /// <para>The maximum number of records returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("maxItem")]
            [Validation(Required=false)]
            public int? MaxItem { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request. Provide this identifier when you troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
