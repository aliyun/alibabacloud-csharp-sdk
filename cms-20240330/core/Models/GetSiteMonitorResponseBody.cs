// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the API request, which can be used to locate the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>69AA0000-0012-4ED1-8100-0123456789AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the site monitoring task, including the probing configuration, scheduling settings, and task status.</para>
        /// </summary>
        [NameInMap("siteMonitor")]
        [Validation(Required=false)]
        public GetSiteMonitorResponseBodySiteMonitor SiteMonitor { get; set; }
        public class GetSiteMonitorResponseBodySiteMonitor : TeaModel {
            /// <summary>
            /// <para>The target address for task probing. HTTP(S) probing uses a URL, and PING probing uses a domain name or an IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.aliyun.com">www.aliyun.com</a></para>
            /// </summary>
            [NameInMap("address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The type of detection points used by the task. For example, <c>PC</c> indicates PC-based detection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PC</para>
            /// </summary>
            [NameInMap("agentGroup")]
            [Validation(Required=false)]
            public string AgentGroup { get; set; }

            /// <summary>
            /// <para>The scheduling configuration for executing probing on specified days of the week and daily time periods.</para>
            /// </summary>
            [NameInMap("customSchedule")]
            [Validation(Required=false)]
            public GetSiteMonitorResponseBodySiteMonitorCustomSchedule CustomSchedule { get; set; }
            public class GetSiteMonitorResponseBodySiteMonitorCustomSchedule : TeaModel {
                /// <summary>
                /// <para>The list of day numbers of the week when probing is executed.</para>
                /// </summary>
                [NameInMap("days")]
                [Validation(Required=false)]
                public List<int?> Days { get; set; }

                /// <summary>
                /// <para>The end hour of the daily probing period, interpreted in the time zone specified by <c>timeZone</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9</para>
                /// </summary>
                [NameInMap("endHour")]
                [Validation(Required=false)]
                public int? EndHour { get; set; }

                /// <summary>
                /// <para>The start hour of the daily probing period, interpreted in the time zone specified by <c>timeZone</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("startHour")]
                [Validation(Required=false)]
                public int? StartHour { get; set; }

                /// <summary>
                /// <para>The time zone used for the daily probing period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

            }

            /// <summary>
            /// <para>The probing interval value configured for the task. The <c>intervalUnit</c> parameter returns the unit marker.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("interval")]
            [Validation(Required=false)]
            public int? Interval { get; set; }

            /// <summary>
            /// <para>The unit marker of the probing interval returned by the API operation. <c>min</c> indicates minutes, and <c>ms</c> indicates milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>min</para>
            /// </summary>
            [NameInMap("intervalUnit")]
            [Validation(Required=false)]
            public string IntervalUnit { get; set; }

            /// <summary>
            /// <para>The list of detection points used by the task, including the city, carrier, and node type of each detection point.</para>
            /// </summary>
            [NameInMap("ispCities")]
            [Validation(Required=false)]
            public List<GetSiteMonitorResponseBodySiteMonitorIspCities> IspCities { get; set; }
            public class GetSiteMonitorResponseBodySiteMonitorIspCities : TeaModel {
                /// <summary>
                /// <para>The code of the city where the detection point is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>546</para>
                /// </summary>
                [NameInMap("city")]
                [Validation(Required=false)]
                public string City { get; set; }

                /// <summary>
                /// <para>The name of the city where the detection point is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hangzhou</para>
                /// </summary>
                [NameInMap("cityName")]
                [Validation(Required=false)]
                public string CityName { get; set; }

                /// <summary>
                /// <para>The code of the carrier to which the detection point belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>465</para>
                /// </summary>
                [NameInMap("isp")]
                [Validation(Required=false)]
                public string Isp { get; set; }

                /// <summary>
                /// <para>The name of the carrier to which the detection point belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Alibaba</para>
                /// </summary>
                [NameInMap("ispName")]
                [Validation(Required=false)]
                public string IspName { get; set; }

                /// <summary>
                /// <para>The node type of the detection point. For example, <c>IDC</c> indicates a data center detection node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IDC</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The extended probing configuration of the task, returned as a JSON string. The configuration items vary depending on the task type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;diagnosis_ping&quot;:false,&quot;failure_rate&quot;:0.5,&quot;ping_num&quot;:13,&quot;diagnosis_mtr&quot;:false,&quot;hops&quot;:30,&quot;traceroute&quot;:0}</para>
            /// </summary>
            [NameInMap("option")]
            [Validation(Required=false)]
            public string Option { get; set; }

            /// <summary>
            /// <para>The region of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acf000000000001</para>
            /// </summary>
            [NameInMap("resourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The resource tags.</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<GetSiteMonitorResponseBodySiteMonitorTags> Tags { get; set; }
            public class GetSiteMonitorResponseBodySiteMonitorTags : TeaModel {
                /// <summary>
                /// <para>The key of the resource tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>team</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the resource tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>a</para>
                /// </summary>
                [NameInMap("value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The returned ID of the site monitoring task, which corresponds to the <c>taskId</c> in the request path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3a64aa01-02bc-4e6d-8f00-0123456789ab</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The name of the site monitoring task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_customScheduleTask</para>
            /// </summary>
            [NameInMap("taskName")]
            [Validation(Required=false)]
            public string TaskName { get; set; }

            /// <summary>
            /// <para>The status code of the site monitoring task. For example, <c>1</c> indicates that the task is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("taskState")]
            [Validation(Required=false)]
            public int? TaskState { get; set; }

            /// <summary>
            /// <para>The probing type of the site monitoring task. For example, <c>PING</c> indicates Ping probing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PING</para>
            /// </summary>
            [NameInMap("taskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The internal network probing configuration in a VPC, including the VPC, vSwitch, security group, and region.</para>
            /// </summary>
            [NameInMap("vpcConfig")]
            [Validation(Required=false)]
            public GetSiteMonitorResponseBodySiteMonitorVpcConfig VpcConfig { get; set; }
            public class GetSiteMonitorResponseBodySiteMonitorVpcConfig : TeaModel {
                /// <summary>
                /// <para>The region ID of the VPC used for internal network probing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The ID of the security group used in the internal network probing configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-bp1000000000000000001</para>
                /// </summary>
                [NameInMap("securityGroupId")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                /// <summary>
                /// <para>The ID of the VPC used for internal network probing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-bp1000000000000000002</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                /// <summary>
                /// <para>The ID of the vSwitch used for internal network probing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-bp1000000000000000003</para>
                /// </summary>
                [NameInMap("vswitchId")]
                [Validation(Required=false)]
                public string VswitchId { get; set; }

            }

        }

    }

}
