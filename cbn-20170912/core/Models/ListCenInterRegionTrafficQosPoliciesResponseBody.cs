// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ListCenInterRegionTrafficQosPoliciesResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to start the next query.</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is available.</description></item>
        /// <item><description>If <b>NextToken</b> has a return value, the value indicates the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113BFD47-63DF-5D9D-972C-033FB9C360CD</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The list of traffic scheduling policies.</para>
        /// </summary>
        [NameInMap("TrafficQosPolicies")]
        [Validation(Required=false)]
        public List<ListCenInterRegionTrafficQosPoliciesResponseBodyTrafficQosPolicies> TrafficQosPolicies { get; set; }
        public class ListCenInterRegionTrafficQosPoliciesResponseBodyTrafficQosPolicies : TeaModel {
            /// <summary>
            /// <para>The bandwidth guarantee mode.</para>
            /// <list type="bullet">
            /// <item><description><b>byBandwidth</b>: Configures QoS queues based on the absolute bandwidth value.</description></item>
            /// <item><description><b>byBandwidthPercent</b>: Configures QoS queues based on the bandwidth percentage.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>byBandwidthPercent</para>
            /// </summary>
            [NameInMap("BandwidthGuaranteeMode")]
            [Validation(Required=false)]
            public string BandwidthGuaranteeMode { get; set; }

            /// <summary>
            /// <para>The description of the traffic scheduling policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>desctest</para>
            /// </summary>
            [NameInMap("TrafficQosPolicyDescription")]
            [Validation(Required=false)]
            public string TrafficQosPolicyDescription { get; set; }

            /// <summary>
            /// <para>The ID of the traffic scheduling policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qos-rnghap5gc8155x****</para>
            /// </summary>
            [NameInMap("TrafficQosPolicyId")]
            [Validation(Required=false)]
            public string TrafficQosPolicyId { get; set; }

            /// <summary>
            /// <para>The name of the traffic scheduling policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nametest</para>
            /// </summary>
            [NameInMap("TrafficQosPolicyName")]
            [Validation(Required=false)]
            public string TrafficQosPolicyName { get; set; }

            /// <summary>
            /// <para>The status of the traffic scheduling policy.</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The policy is being created.</description></item>
            /// <item><description><b>Active</b>: The policy is available.</description></item>
            /// <item><description><b>Modifying</b>: The policy is being modified.</description></item>
            /// <item><description><b>Deleting</b>: The policy is being deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Creating</para>
            /// </summary>
            [NameInMap("TrafficQosPolicyStatus")]
            [Validation(Required=false)]
            public string TrafficQosPolicyStatus { get; set; }

            /// <summary>
            /// <para>The list of queues.</para>
            /// </summary>
            [NameInMap("TrafficQosQueues")]
            [Validation(Required=false)]
            public List<ListCenInterRegionTrafficQosPoliciesResponseBodyTrafficQosPoliciesTrafficQosQueues> TrafficQosQueues { get; set; }
            public class ListCenInterRegionTrafficQosPoliciesResponseBodyTrafficQosPoliciesTrafficQosQueues : TeaModel {
                /// <summary>
                /// <para>The inter-region bandwidth allocated to the current queue when the bandwidth guarantee mode is set to the absolute value mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Bandwidth")]
                [Validation(Required=false)]
                public string Bandwidth { get; set; }

                /// <summary>
                /// <para>The DSCP values of the traffic packets to be matched by the current queue.</para>
                /// </summary>
                [NameInMap("Dscps")]
                [Validation(Required=false)]
                public List<int?> Dscps { get; set; }

                /// <summary>
                /// <para>The effective bandwidth of the current queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.35</para>
                /// </summary>
                [NameInMap("EffectiveBandwidth")]
                [Validation(Required=false)]
                public string EffectiveBandwidth { get; set; }

                /// <summary>
                /// <para>The description of the queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>desctest</para>
                /// </summary>
                [NameInMap("QosQueueDescription")]
                [Validation(Required=false)]
                public string QosQueueDescription { get; set; }

                /// <summary>
                /// <para>The ID of the queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qos-queue-njcrmr9fiu1jii****</para>
                /// </summary>
                [NameInMap("QosQueueId")]
                [Validation(Required=false)]
                public string QosQueueId { get; set; }

                /// <summary>
                /// <para>The name of the queue.</para>
                /// 
                /// <b>Example:</b>
                /// <para>namtest</para>
                /// </summary>
                [NameInMap("QosQueueName")]
                [Validation(Required=false)]
                public string QosQueueName { get; set; }

                /// <summary>
                /// <para>The percentage of the inter-region bandwidth allocated to the current queue when the bandwidth guarantee mode is set to the percentage mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RemainBandwidthPercent")]
                [Validation(Required=false)]
                public int? RemainBandwidthPercent { get; set; }

            }

            /// <summary>
            /// <para>The ID of the network instance connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr-attach-q7ct7c06jpw***</para>
            /// </summary>
            [NameInMap("TransitRouterAttachmentId")]
            [Validation(Required=false)]
            public string TransitRouterAttachmentId { get; set; }

            /// <summary>
            /// <para>The ID of the transit router instance, which is used to forward routing traffic.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr-2ze4ta4v32umj0rb***</para>
            /// </summary>
            [NameInMap("TransitRouterId")]
            [Validation(Required=false)]
            public string TransitRouterId { get; set; }

        }

    }

}
