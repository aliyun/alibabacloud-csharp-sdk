// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class ListWorkspacesResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListWorkspacesResponseBodyData Data { get; set; }
        public class ListWorkspacesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>是否还有下一页。为 true 时使用返回的 NextToken 继续查询。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>本页查询返回的记录列表。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListWorkspacesResponseBodyDataItems> Items { get; set; }
            public class ListWorkspacesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>客户VPC ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1example00000000001</para>
                /// </summary>
                [NameInMap("CustomerVpcId")]
                [Validation(Required=false)]
                public string CustomerVpcId { get; set; }

                /// <summary>
                /// <para>客户VPC地域。</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("CustomerVpcRegion")]
                [Validation(Required=false)]
                public string CustomerVpcRegion { get; set; }

                /// <summary>
                /// <para>对该条目内容或用途的说明。</para>
                /// 
                /// <b>Example:</b>
                /// <para>验证测试环境中的登录功能</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>名称。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>登录回归</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>地域 ID。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>工作空间的唯一标识，可用于查询该空间下的测试资源。</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>de608ced-5ecb-5e84-bb6a-ce3147af80f9</para>
                /// </summary>
                [NameInMap("WorkspaceId")]
                [Validation(Required=false)]
                public string WorkspaceId { get; set; }

            }

            /// <summary>
            /// <para>单页最多返回的记录数。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>分页令牌。继续查询时沿用上一页返回的值，并保持筛选条件一致。</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJwYWdlIjoyfQ</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>请求的唯一标识，可用于定位本次调用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>072a44b4-39bf-52c5-8427-55e9e2636c18</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
