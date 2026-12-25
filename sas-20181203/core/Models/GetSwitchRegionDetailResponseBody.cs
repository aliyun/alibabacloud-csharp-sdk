// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetSwitchRegionDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetSwitchRegionDetailResponseBodyData Data { get; set; }
        public class GetSwitchRegionDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the authorization operation was modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1692858597000</para>
            /// </summary>
            [NameInMap("GmtIsAgreeModified")]
            [Validation(Required=false)]
            public long? GmtIsAgreeModified { get; set; }

            /// <summary>
            /// <para>The notification time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1692858597000</para>
            /// </summary>
            [NameInMap("GmtNoticed")]
            [Validation(Required=false)]
            public long? GmtNoticed { get; set; }

            /// <summary>
            /// <para>Indicates whether the migration is approved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsAgree")]
            [Validation(Required=false)]
            public string IsAgree { get; set; }

            /// <summary>
            /// <para>Indicates whether the notification has been sent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YES</para>
            /// </summary>
            [NameInMap("IsNoticed")]
            [Validation(Required=false)]
            public string IsNoticed { get; set; }

            /// <summary>
            /// <para>Indicates whether to display a pop-up window to the user. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: Yes. A pop-up window is displayed.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: No. No pop-up window is displayed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("NeedNotice")]
            [Validation(Required=false)]
            public bool? NeedNotice { get; set; }

            /// <summary>
            /// <para>Indicates whether to switch to the new console. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: Yes. You need to switch to the new console.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: No. You still use the legacy console.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("NeedSwitch")]
            [Validation(Required=false)]
            public bool? NeedSwitch { get; set; }

            /// <summary>
            /// <para>The switchover status of the region.</para>
            /// </summary>
            [NameInMap("RegionStatus")]
            [Validation(Required=false)]
            public List<GetSwitchRegionDetailResponseBodyDataRegionStatus> RegionStatus { get; set; }
            public class GetSwitchRegionDetailResponseBodyDataRegionStatus : TeaModel {
                /// <summary>
                /// <para>The number of ECS instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>27</para>
                /// </summary>
                [NameInMap("EcsCount")]
                [Validation(Required=false)]
                public int? EcsCount { get; set; }

                /// <summary>
                /// <para>The scheduled migration time. The value is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1692858597000</para>
                /// </summary>
                [NameInMap("GmtPlanSwitchTime")]
                [Validation(Required=false)]
                public long? GmtPlanSwitchTime { get; set; }

                /// <summary>
                /// <para>The region where the server is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>us-east-1</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The migration status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>0</b>: Pending migration.</description></item>
                /// <item><description><b>1</b>: Switchover successful.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public int? Status { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30CBF632-109F-596F-97F2-451C8B2A****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
