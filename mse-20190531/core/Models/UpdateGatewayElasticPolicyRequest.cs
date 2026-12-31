// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class UpdateGatewayElasticPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The language of the response. A value of zh indicates Chinese, and a value of en indicates English. Default value: zh.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("AcceptLanguage")]
        [Validation(Required=false)]
        public string AcceptLanguage { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable auto scaling. This parameter is required. A value of true indicates that auto scaling is enabled or the policy is updated. A value of false indicates shutdown. After auto scaling is disabled, no automatic release is performed on existing elastic nodes, and they continue to incur charges.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Elastic")]
        [Validation(Required=false)]
        public bool? Elastic { get; set; }

        /// <summary>
        /// <para>The scaling method. This parameter is required when auto scaling is enabled. CronHPA indicates time-based scaling, and AutoHPA indicates load-based scaling.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CronHPA</para>
        /// </summary>
        [NameInMap("ElasticType")]
        [Validation(Required=false)]
        public string ElasticType { get; set; }

        /// <summary>
        /// <para>The time periods during which automatic scale-in is allowed daily. This parameter is required when you use AutoHPA. You can configure 1 to 3 non-overlapping time periods, which cannot cover the entire day. Automatic scale-out is still allowed outside these time periods.</para>
        /// </summary>
        [NameInMap("EnableScaleTimePolicyList")]
        [Validation(Required=false)]
        public List<UpdateGatewayElasticPolicyRequestEnableScaleTimePolicyList> EnableScaleTimePolicyList { get; set; }
        public class UpdateGatewayElasticPolicyRequestEnableScaleTimePolicyList : TeaModel {
            /// <summary>
            /// <para>The end time for allowed automatic scale-in, based on UTC+8. The format is HH:mm in the 24-hour clock system. If the end time is earlier than the start time, it indicates that the period ends on the next day.</para>
            /// 
            /// <b>Example:</b>
            /// <para>06:00</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The start time for allowed automatic scale-in, based on UTC+8. The format is HH:mm in the 24-hour clock system.</para>
            /// 
            /// <b>Example:</b>
            /// <para>01:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

        /// <summary>
        /// <para>The unique ID of the target gateway. This parameter is required. You can view the ID in the cloud-native gateway list in the MSE console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-1a2b3c4d5e6f****</para>
        /// </summary>
        [NameInMap("GatewayUniqueId")]
        [Validation(Required=false)]
        public string GatewayUniqueId { get; set; }

        /// <summary>
        /// <para>Specifies the load watermark for scaling when you use AutoHPA. A value of true indicates that the warning watermark is used. A value of false indicates that the safe watermark is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("LoadWarningThreshold")]
        [Validation(Required=false)]
        public bool? LoadWarningThreshold { get; set; }

        /// <summary>
        /// <para>The maximum total number of nodes for the gateway when scaling based on load watermarks, including fixed nodes. This parameter is required when you use AutoHPA. The value must be greater than the number of fixed nodes. The default upper limit is twice the number of fixed nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxReplica")]
        [Validation(Required=false)]
        public int? MaxReplica { get; set; }

        /// <summary>
        /// <para>The scheduled scaling policy executed daily based on UTC+8. This parameter is required when you use CronHPA. You can configure Settings for 1 to 3 time periods. Each period must be at least 2 hours long and can span across days. Time periods cannot overlap, and the start and end times cannot be duplicated. Commit the complete list of time periods when you update the policy.</para>
        /// </summary>
        [NameInMap("TimePolicyList")]
        [Validation(Required=false)]
        public List<UpdateGatewayElasticPolicyRequestTimePolicyList> TimePolicyList { get; set; }
        public class UpdateGatewayElasticPolicyRequestTimePolicyList : TeaModel {
            /// <summary>
            /// <para>The target total number of nodes for the gateway during the time period, including fixed nodes. The value must be greater than the number of fixed nodes. The default upper limit is twice the number of fixed nodes. For example, if the gateway has 10 fixed nodes, setting this parameter to 20 indicates that 10 elastic nodes are added.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("DesiredReplica")]
            [Validation(Required=false)]
            public int? DesiredReplica { get; set; }

            /// <summary>
            /// <para>The end time for scheduled scale-out, based on UTC+8. The format is HH:mm in the 24-hour clock system. If the end time is earlier than the start time, it indicates that the period ends on the next day. After the time period ends, the gateway is scaled in to the fixed number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14:00</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The start time for scheduled scale-out, based on UTC+8. The format is HH:mm in the 24-hour clock system.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

    }

}
