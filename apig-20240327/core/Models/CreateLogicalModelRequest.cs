// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateLogicalModelRequest : TeaModel {
        /// <summary>
        /// <para>The billing basis for FinOps credits. If you set this parameter to Logical, unified pricing is applied based on the entry. If you set this parameter to Actual, pricing is applied based on the actual executed model. The default value for creation is Actual. If this parameter is omitted during an update, the original configuration is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Logical</para>
        /// </summary>
        [NameInMap("billingMode")]
        [Validation(Required=false)]
        public string BillingMode { get; set; }

        /// <summary>
        /// <para>The call strategy. This parameter is required for new write requests using the Auto policy. Valid values: balanced, cheap, fast, and quality. The new version uses only the basic call name. Do not submit this parameter for the Mapping and Weighted policies. The server performs conditional validation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>balanced</para>
        /// </summary>
        [NameInMap("callStrategy")]
        [Validation(Required=false)]
        public string CallStrategy { get; set; }

        /// <summary>
        /// <para>The credit configuration. This parameter is provided only when the billingMode parameter is set to Logical. You must specify the credits per million tokens for input, output, and cache hits. The value 0 is allowed.</para>
        /// </summary>
        [NameInMap("credit")]
        [Validation(Required=false)]
        public CreateLogicalModelRequestCredit Credit { get; set; }
        public class CreateLogicalModelRequestCredit : TeaModel {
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
            /// <para>The unit price per million input tokens, in credits. The cached portion is billed based on the cacheCost parameter. The value cannot be less than 0.</para>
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
            /// <para>The pricing type. Valid value: fixed, which indicates that credits are deducted based on a fixed unit price.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The ordered fallback targets. You can specify up to 5 fallback targets. They are deduplicated by the actual card ID and can be an empty array.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("fallbackTargets")]
        [Validation(Required=false)]
        public List<CreateLogicalModelRequestFallbackTargets> FallbackTargets { get; set; }
        public class CreateLogicalModelRequestFallbackTargets : TeaModel {
            /// <summary>
            /// <para>The ID of the actual source card in the same instance.</para>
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
        /// <para>The AI gateway to which the logical model belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-d00000000000000000000</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The client logical call name. The name can be up to 256 bytes in UTF-8 encoding, and cannot contain spaces or slashes or start with auto.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>beta-chat</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The response model. If you set this parameter to Actual, the public name of the actual model is returned. If you set this parameter to Logical, the entry name is returned, including Server-Sent Events (SSE).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Actual</para>
        /// </summary>
        [NameInMap("responseModel")]
        [Validation(Required=false)]
        public string ResponseModel { get; set; }

        /// <summary>
        /// <para>The routing policy. Valid values: Mapping, Weighted, and Auto. If you set this parameter to Auto, the targets parameter must be an empty array and the slots parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weighted</para>
        /// </summary>
        [NameInMap("routingPolicy")]
        [Validation(Required=false)]
        public string RoutingPolicy { get; set; }

        /// <summary>
        /// <para>The slots. This parameter is submitted only for the Auto policy. Each of the simple, standard, and complex slots can contain 1 to 3 source cards. The three slots are globally deduplicated by modelCardId. Omit this parameter for the Mapping and Weighted policies.</para>
        /// </summary>
        [NameInMap("slots")]
        [Validation(Required=false)]
        public CreateLogicalModelRequestSlots Slots { get; set; }
        public class CreateLogicalModelRequestSlots : TeaModel {
            /// <summary>
            /// <para>The complex slot, which can contain 1 to 3 source cards. The three slots are globally deduplicated by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("complex")]
            [Validation(Required=false)]
            public List<CreateLogicalModelRequestSlotsComplex> Complex { get; set; }
            public class CreateLogicalModelRequestSlotsComplex : TeaModel {
                /// <summary>
                /// <para>The ID of the actual source card in the same instance. The ID starts with msc-. VMs or service overrides are not supported.</para>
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
            /// <para>The simple slot, which can contain 1 to 3 source cards. The three slots are globally deduplicated by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("simple")]
            [Validation(Required=false)]
            public List<CreateLogicalModelRequestSlotsSimple> Simple { get; set; }
            public class CreateLogicalModelRequestSlotsSimple : TeaModel {
                /// <summary>
                /// <para>The ID of the actual source card in the same instance. The ID starts with msc-. VMs or service overrides are not supported.</para>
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
            /// <para>The standard slot, which can contain 1 to 3 source cards. The three slots are globally deduplicated by modelCardId.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("standard")]
            [Validation(Required=false)]
            public List<CreateLogicalModelRequestSlotsStandard> Standard { get; set; }
            public class CreateLogicalModelRequestSlotsStandard : TeaModel {
                /// <summary>
                /// <para>The ID of the actual source card in the same instance. The ID starts with msc-. VMs or service overrides are not supported.</para>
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
        /// <para>The primary targets. For the Mapping policy, exactly one target is allowed. For the Weighted policy, the sum of the original relative weights must be greater than 0. For the Auto policy, this parameter must be an empty array.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("targets")]
        [Validation(Required=false)]
        public List<CreateLogicalModelRequestTargets> Targets { get; set; }
        public class CreateLogicalModelRequestTargets : TeaModel {
            /// <summary>
            /// <para>The ID of the actual source model card in the same instance. The ID starts with msc-. Virtual machines (VMs) or service overrides are not supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msc-d00000000000000000000</para>
            /// </summary>
            [NameInMap("modelCardId")]
            [Validation(Required=false)]
            public string ModelCardId { get; set; }

            /// <summary>
            /// <para>The weight. The value must be an integer from 0 to 10000 and is saved as is. For the Mapping policy, 0 is allowed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("weight")]
            [Validation(Required=false)]
            public int? Weight { get; set; }

        }

        /// <summary>
        /// <para>The idempotency token generated by the caller to identify the same creation or retry operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b1907ca4-952c-4c5f-8d1f-0aa6ae339c96</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
