// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class ListQuotasResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of resource quotas.</para>
        /// </summary>
        [NameInMap("Quotas")]
        [Validation(Required=false)]
        public List<ListQuotasResponseBodyQuotas> Quotas { get; set; }
        public class ListQuotasResponseBodyQuotas : TeaModel {
            /// <summary>
            /// <para>The alias of the resource quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Default quota</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The ID of the quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1828233</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The billing mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>isolate: subscription.</description></item>
            /// <item><description>share: pay-as-you-go.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>isolate</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The name of the quota.</para>
            /// 
            /// <b>Example:</b>
            /// <para>quota-name</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The product name. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PAI_isolate: PAI subscription resource group (PAI CPU).</description></item>
            /// <item><description>PAI_share: PAI pay-as-you-go resource group (PAI GPU).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PAI_share</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The type of the resource quota. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PAI: MaxCompute GPU resource group clusters.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PAI</para>
            /// </summary>
            [NameInMap("QuotaType")]
            [Validation(Required=false)]
            public string QuotaType { get; set; }

            /// <summary>
            /// <para>The list of specification descriptions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;cu&quot;:&quot;11500&quot;,&quot;minCu&quot;:&quot;2300&quot;,&quot;parentId&quot;:&quot;0&quot;}</para>
            /// </summary>
            [NameInMap("Specs")]
            [Validation(Required=false)]
            public List<ListQuotasResponseBodyQuotasSpecs> Specs { get; set; }
            public class ListQuotasResponseBodyQuotasSpecs : TeaModel {
                /// <summary>
                /// <para>The name of the specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cu</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The type. This field can be empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>string</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The value of the specification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11500</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The number of resource quotas that meet the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
