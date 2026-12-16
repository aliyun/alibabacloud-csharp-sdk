// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListAiBomResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of AI-BOM records. Each row corresponds to the statistics of a BOM asset subtype.</para>
        /// </summary>
        [NameInMap("List")]
        [Validation(Required=false)]
        public List<ListAiBomResponseBodyList> List { get; set; }
        public class ListAiBomResponseBodyList : TeaModel {
            /// <summary>
            /// <para>The BOM asset name, which is the asset subtype identifier. For valid values, see the BomName request parameter. For AI services and tools, this field specifies the specific service or tool name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecsInstance</para>
            /// </summary>
            [NameInMap("BomName")]
            [Validation(Required=false)]
            public string BomName { get; set; }

            /// <summary>
            /// <para>The display name of the BOM asset, which is translated and returned based on the Lang parameter. For AI tools and components (BomType=4), the tool name is directly returned. If the translation fails, the original identifier is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS instance</para>
            /// </summary>
            [NameInMap("BomShowName")]
            [Validation(Required=false)]
            public string BomShowName { get; set; }

            /// <summary>
            /// <para>The BOM type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: AI workload.</description></item>
            /// <item><description><b>1</b>: AI image artifact.</description></item>
            /// <item><description><b>2</b>: AI development and training.</description></item>
            /// <item><description><b>3</b>: AI service.</description></item>
            /// <item><description><b>4</b>: AI tool and component.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("BomType")]
            [Validation(Required=false)]
            public int? BomType { get; set; }

            /// <summary>
            /// <para>The display name of the BOM type, which is translated and returned based on the Lang parameter. The corresponding Chinese values are: AI工作负载, AI镜像制品, AI开发与训练, AI服务, and AI工具与组件.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AI workload</para>
            /// </summary>
            [NameInMap("BomTypeShowName")]
            [Validation(Required=false)]
            public string BomTypeShowName { get; set; }

            /// <summary>
            /// <para>The number of assets of the BOM asset subtype.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The extended information, which is a JSON string. Internal keys: vendor (cloud provider code: 0=Alibaba Cloud, 3=Tencent Cloud, 4=Huawei Cloud, 5=Azure, 7=AWS), assetType/assetSubType (CSPM cloud asset type/subtype code), and assetId (cloud asset dimension ID). Records for AI services (BomType=3) contain secretKeyList (the list of associated key sensitive file identifiers). This field is empty for AI tools and components (BomType=4). Keys with empty values are not returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;vendor&quot;:0,&quot;assetType&quot;:53}</para>
            /// </summary>
            [NameInMap("ExtendInfo")]
            [Validation(Required=false)]
            public string ExtendInfo { get; set; }

            /// <summary>
            /// <para>The number of assets with risks in the BOM asset subtype. For ECS images and snapshots, this field counts agentless detection risks. For other assets, this field counts Cloud Security Posture Management (CSPM) risks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskCount")]
            [Validation(Required=false)]
            public long? RiskCount { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries per page for token-based pagination. This is a reserved field and is not returned in the current implementation. It is always empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page. This is a reserved field and is not returned in the current implementation. It is always empty. Use PageInfo for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListAiBomResponseBodyPageInfo PageInfo { get; set; }
        public class ListAiBomResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The actual number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. This ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
