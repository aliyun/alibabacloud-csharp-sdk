// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListAdInsertionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of ad insertion configurations.</para>
        /// </summary>
        [NameInMap("Configs")]
        [Validation(Required=false)]
        public List<ListAdInsertionsResponseBodyConfigs> Configs { get; set; }
        public class ListAdInsertionsResponseBodyConfigs : TeaModel {
            /// <summary>
            /// <para>The ad marker passthrough settings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ON</para>
            /// </summary>
            [NameInMap("AdMarkerPassthrough")]
            [Validation(Required=false)]
            public string AdMarkerPassthrough { get; set; }

            /// <summary>
            /// <para>The URL of the ad decision server.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://ads.com/ad1?param1=%5Bpalyer_params.p1%5D">http://ads.com/ad1?param1=[palyer_params.p1]</a></para>
            /// </summary>
            [NameInMap("AdsUrl")]
            [Validation(Required=false)]
            public string AdsUrl { get; set; }

            /// <summary>
            /// <para>The CDN configuration.</para>
            /// </summary>
            [NameInMap("CdnConfig")]
            [Validation(Required=false)]
            public ListAdInsertionsResponseBodyConfigsCdnConfig CdnConfig { get; set; }
            public class ListAdInsertionsResponseBodyConfigsCdnConfig : TeaModel {
                /// <summary>
                /// <para>The CDN prefix for ad segments.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
                /// </summary>
                [NameInMap("AdSegmentUrlPrefix")]
                [Validation(Required=false)]
                public string AdSegmentUrlPrefix { get; set; }

                /// <summary>
                /// <para>The CDN prefix for video content segments.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://cdn.com/">http://cdn.com/</a></para>
                /// </summary>
                [NameInMap("ContentSegmentUrlPrefix")]
                [Validation(Required=false)]
                public string ContentSegmentUrlPrefix { get; set; }

            }

            /// <summary>
            /// <para>The aliases of the dynamic configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///       &quot;player_params.p1&quot;: {
            ///             &quot;1&quot;: &quot;abc&quot;
            ///       }
            /// }</para>
            /// </summary>
            [NameInMap("ConfigAliases")]
            [Validation(Required=false)]
            public string ConfigAliases { get; set; }

            /// <summary>
            /// <para>The prefix of the content URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://source.com/">https://source.com/</a></para>
            /// </summary>
            [NameInMap("ContentUrlPrefix")]
            [Validation(Required=false)]
            public string ContentUrlPrefix { get; set; }

            /// <summary>
            /// <para>The creation time. The time follows the ISO 8601 standard in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-13T08:26:09Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The last modified time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-06-13T08:26:09Z</para>
            /// </summary>
            [NameInMap("LastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The manifest endpoint configuration.</para>
            /// </summary>
            [NameInMap("ManifestEndpointConfig")]
            [Validation(Required=false)]
            public ListAdInsertionsResponseBodyConfigsManifestEndpointConfig ManifestEndpointConfig { get; set; }
            public class ListAdInsertionsResponseBodyConfigsManifestEndpointConfig : TeaModel {
                /// <summary>
                /// <para>The prefix of the DASH manifest endpoint.</para>
                /// </summary>
                [NameInMap("DashPrefix")]
                [Validation(Required=false)]
                public string DashPrefix { get; set; }

                /// <summary>
                /// <para>The prefix of the HLS manifest endpoint.</para>
                /// </summary>
                [NameInMap("HlsPrefix")]
                [Validation(Required=false)]
                public string HlsPrefix { get; set; }

            }

            /// <summary>
            /// <para>The name of the ad insertion configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my_ad</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The threshold for personalization configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PersonalizationThreshold")]
            [Validation(Required=false)]
            public int? PersonalizationThreshold { get; set; }

            /// <summary>
            /// <para>The URL of the slate ad.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://storage.com/slate1.mp4">http://storage.com/slate1.mp4</a></para>
            /// </summary>
            [NameInMap("SlateAdUrl")]
            [Validation(Required=false)]
            public string SlateAdUrl { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return for the next page of results. When this parameter is specified, pagination parameters are ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. When this parameter is specified, pagination parameters are ignored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>*<em><b><b>8EqYpQbZ6Eh7+Zz8DxVYoQ</b></b></em></para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number.</para>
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
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: asc (ascending order by creation time) and desc (descending order by creation time).</para>
        /// 
        /// <b>Example:</b>
        /// <para>asc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
