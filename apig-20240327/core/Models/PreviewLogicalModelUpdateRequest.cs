// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class PreviewLogicalModelUpdateRequest : TeaModel {
        /// <summary>
        /// <para>The billing basis for FinOps credits. If Logical is specified, unified pricing is applied based on the entry. If Actual is specified, pricing is applied based on the actual executed model. The default value for creation is Actual. If omitted during an update, the original configuration is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Logical</para>
        /// </summary>
        [NameInMap("billingMode")]
        [Validation(Required=false)]
        public string BillingMode { get; set; }

        /// <summary>
        /// <para>The call strategy. Required for new Auto requests. Valid values: balanced, cheap, fast, and quality. The new version uses only the basic call name. Do not submit this parameter for Mapping or Weighted. The server performs conditional validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("callStrategy")]
        [Validation(Required=false)]
        public string CallStrategy { get; set; }

        /// <summary>
        /// <para>The credit configuration. Provided only when Logical is specified. Specifies the credits per million tokens for input, output, and cache hits. All three fields are required and can be zero.</para>
        /// </summary>
        [NameInMap("credit")]
        [Validation(Required=false)]
        public PreviewLogicalModelUpdateRequestCredit Credit { get; set; }
        public class PreviewLogicalModelUpdateRequestCredit : TeaModel {
            /// <summary>
            /// <para>The unit price per million cache hit tokens, in credits. The value cannot be less than 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("cacheCost")]
            [Validation(Required=false)]
            public float? CacheCost { get; set; }

            /// <summary>
            /// <para>The unit price per million input tokens, in credits. The cached portion is billed based on cacheCost. The value cannot be less than 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>17</para>
            /// </summary>
            [NameInMap("inputCost")]
            [Validation(Required=false)]
            public float? InputCost { get; set; }

            /// <summary>
            /// <para>The unit price per million output tokens, in credits. The value cannot be less than 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23</para>
            /// </summary>
            [NameInMap("outputCost")]
            [Validation(Required=false)]
            public float? OutputCost { get; set; }

            /// <summary>
            /// <para>The pricing type. Valid values: fixed, which indicates that credits are deducted based on a fixed unit price.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The ordered fallback targets. Specify up to 5 targets. Targets are deduplicated by actual card ID. An empty array is allowed.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("fallbackTargets")]
        [Validation(Required=false)]
        public List<PreviewLogicalModelUpdateRequestFallbackTargets> FallbackTargets { get; set; }
        public class PreviewLogicalModelUpdateRequestFallbackTargets : TeaModel {
            /// <summary>
            /// <para>The actual source card ID within the same instance.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msc-d00000000000000000000</para>
            /// </summary>
            [NameInMap("modelCardId")]
            [Validation(Required=false)]
            public string ModelCardId { get; set; }

        }

        /// <summary>
        /// <para>The client logical call name. It must be encoded in UTF-8, up to 256 bytes in length, contain no whitespace or slashes, and not start with auto.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>beta-chat</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The response model. If Actual is specified, the public name of the actual model is returned. If Logical is specified, the entry name is returned, including SSE.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Actual</para>
        /// </summary>
        [NameInMap("responseModel")]
        [Validation(Required=false)]
        public string ResponseModel { get; set; }

        /// <summary>
        /// <para>The routing policy. Valid values: Mapping, Weighted, and Auto. If Auto is specified, targets must be an empty array and slots is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weighted</para>
        /// </summary>
        [NameInMap("routingPolicy")]
        [Validation(Required=false)]
        public string RoutingPolicy { get; set; }

        /// <summary>
        /// <para>The slots. Required only for Auto. Specify 1 to 3 source cards for each of the simple, standard, and complex slots. Cards are globally deduplicated across the three slots by modelCardId. Omit this parameter for Mapping and Weighted.</para>
        /// </summary>
        [NameInMap("slots")]
        [Validation(Required=false)]
        public PreviewLogicalModelUpdateRequestSlots Slots { get; set; }
        public class PreviewLogicalModelUpdateRequestSlots : TeaModel {
            /// <summary>
            /// <para>The complex slot. Specify 1 to 3 source cards. Cards are globally deduplicated across the three slots by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("complex")]
            [Validation(Required=false)]
            public List<PreviewLogicalModelUpdateRequestSlotsComplex> Complex { get; set; }
            public class PreviewLogicalModelUpdateRequestSlotsComplex : TeaModel {
                /// <summary>
                /// <para>The actual source card ID within the same instance, which uses the msc- prefix. VM or service overrides are not supported.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>msc-d00000000000000000000</para>
                /// </summary>
                [NameInMap("modelCardId")]
                [Validation(Required=false)]
                public string ModelCardId { get; set; }

            }

            /// <summary>
            /// <para>The simple slot. Specify 1 to 3 source cards. Cards are globally deduplicated across the three slots by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("simple")]
            [Validation(Required=false)]
            public List<PreviewLogicalModelUpdateRequestSlotsSimple> Simple { get; set; }
            public class PreviewLogicalModelUpdateRequestSlotsSimple : TeaModel {
                /// <summary>
                /// <para>The actual source card ID within the same instance, which uses the msc- prefix. VM or service overrides are not supported.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>msc-d00000000000000000000</para>
                /// </summary>
                [NameInMap("modelCardId")]
                [Validation(Required=false)]
                public string ModelCardId { get; set; }

            }

            /// <summary>
            /// <para>The standard slot. Specify 1 to 3 source cards. Cards are globally deduplicated across the three slots by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("standard")]
            [Validation(Required=false)]
            public List<PreviewLogicalModelUpdateRequestSlotsStandard> Standard { get; set; }
            public class PreviewLogicalModelUpdateRequestSlotsStandard : TeaModel {
                /// <summary>
                /// <para>The actual source card ID within the same instance, which uses the msc- prefix. VM or service overrides are not supported.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>msc-d00000000000000000000</para>
                /// </summary>
                [NameInMap("modelCardId")]
                [Validation(Required=false)]
                public string ModelCardId { get; set; }

            }

        }

        /// <summary>
        /// <para>The primary targets. For Mapping, exactly one item is allowed. For Weighted, the sum of original relative weights must be greater than 0. For Auto, this must be an empty array.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("targets")]
        [Validation(Required=false)]
        public List<PreviewLogicalModelUpdateRequestTargets> Targets { get; set; }
        public class PreviewLogicalModelUpdateRequestTargets : TeaModel {
            /// <summary>
            /// <para>The actual source model card ID within the same instance, which uses the msc- prefix. VM or service overrides are not supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msc-d00000000000000000000</para>
            /// </summary>
            [NameInMap("modelCardId")]
            [Validation(Required=false)]
            public string ModelCardId { get; set; }

            /// <summary>
            /// <para>The weight. Valid values: integers from 0 to 10000. The original value is saved. For Mapping, 0 is allowed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("weight")]
            [Validation(Required=false)]
            public int? Weight { get; set; }

        }

    }

}
