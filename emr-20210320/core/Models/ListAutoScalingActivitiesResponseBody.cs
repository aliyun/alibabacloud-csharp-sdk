// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListAutoScalingActivitiesResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of records returned for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The position of the returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C8944****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The scaling activity list.</para>
        /// </summary>
        [NameInMap("ScalingActivities")]
        [Validation(Required=false)]
        public List<ListAutoScalingActivitiesResponseBodyScalingActivities> ScalingActivities { get; set; }
        public class ListAutoScalingActivitiesResponseBodyScalingActivities : TeaModel {
            /// <summary>
            /// <para>The ID of the scaling activity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>asa-36373b084d6b4b13aa50f4129a9e****</para>
            /// </summary>
            [NameInMap("ActivityId")]
            [Validation(Required=false)]
            public string ActivityId { get; set; }

            /// <summary>
            /// <para>The state of the scaling activity. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>REJECTED: Rejected.</description></item>
            /// <item><description>SUCCESSFUL: Successful.</description></item>
            /// <item><description>FAILED: Failed.</description></item>
            /// <item><description>IN_PROGRESS: In progress.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>IN_PROGRESS</para>
            /// </summary>
            [NameInMap("ActivityState")]
            [Validation(Required=false)]
            public string ActivityState { get; set; }

            /// <summary>
            /// <para>The type of the scaling activity. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SCALE_OUT: Scale-out.</description></item>
            /// <item><description>SCALE_IN: Scale-in.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SCALE_OUT</para>
            /// </summary>
            [NameInMap("ActivityType")]
            [Validation(Required=false)]
            public string ActivityType { get; set; }

            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-b933c5aac8fe****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The description of the scaling activity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>clusterId not exist</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The end time of the scaling activity. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1639715634819</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public long? EndTime { get; set; }

            /// <summary>
            /// <para>The expected number of instances to be scaled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("ExpectNum")]
            [Validation(Required=false)]
            public int? ExpectNum { get; set; }

            /// <summary>
            /// <para>The details of the instance types.</para>
            /// </summary>
            [NameInMap("InstanceTypeDetails")]
            [Validation(Required=false)]
            public List<ListAutoScalingActivitiesResponseBodyScalingActivitiesInstanceTypeDetails> InstanceTypeDetails { get; set; }
            public class ListAutoScalingActivitiesResponseBodyScalingActivitiesInstanceTypeDetails : TeaModel {
                /// <summary>
                /// <para>The name of the instance type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ecs.g6.xlarge</para>
                /// </summary>
                [NameInMap("InstanceType")]
                [Validation(Required=false)]
                public string InstanceType { get; set; }

                /// <summary>
                /// <para>The list of pay-as-you-go instance IDs.</para>
                /// </summary>
                [NameInMap("OnDemandInstanceIds")]
                [Validation(Required=false)]
                public List<string> OnDemandInstanceIds { get; set; }

                /// <summary>
                /// <para>The list of spot instance IDs.</para>
                /// </summary>
                [NameInMap("SpotInstanceIds")]
                [Validation(Required=false)]
                public List<string> SpotInstanceIds { get; set; }

            }

            /// <summary>
            /// <para>The number of instances for each instance type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ecs.r6.xlarge&quot;:2}</para>
            /// </summary>
            [NameInMap("InstanceTypeToNum")]
            [Validation(Required=false)]
            public Dictionary<string, int?> InstanceTypeToNum { get; set; }

            /// <summary>
            /// <para>The node group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ng-869471354ecd****</para>
            /// </summary>
            [NameInMap("NodeGroupId")]
            [Validation(Required=false)]
            public string NodeGroupId { get; set; }

            /// <summary>
            /// <para>The name of the node group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task-01</para>
            /// </summary>
            [NameInMap("NodeGroupName")]
            [Validation(Required=false)]
            public string NodeGroupName { get; set; }

            /// <summary>
            /// <para>The ID of the operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>op-13c37a77c505****</para>
            /// </summary>
            [NameInMap("OperationId")]
            [Validation(Required=false)]
            public string OperationId { get; set; }

            /// <summary>
            /// <para>The type of the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIORITY</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

            /// <summary>
            /// <para>The name of the scaling rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>scaling-out-memory</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>The start time of the scaling activity. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1639714634819</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries that meet the request conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
