// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateSiteMonitorRequest : TeaModel {
        /// <summary>
        /// <para>The address of the monitored object. For HTTP probing, you can specify an HTTP or HTTPS URL.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com">http://www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("address")]
        [Validation(Required=false)]
        public string Address { get; set; }

        /// <summary>
        /// <para>The detection point group used by the probing task. For example, <c>PC</c> indicates the PC client, and <c>FC</c> indicates VPC internal network probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PC</para>
        /// </summary>
        [NameInMap("agentGroup")]
        [Validation(Required=false)]
        public string AgentGroup { get; set; }

        /// <summary>
        /// <para>The custom probing period. You can set when to execute probing by day of the week, start and end hours, and time zone.</para>
        /// </summary>
        [NameInMap("customSchedule")]
        [Validation(Required=false)]
        public CreateSiteMonitorRequestCustomSchedule CustomSchedule { get; set; }
        public class CreateSiteMonitorRequestCustomSchedule : TeaModel {
            /// <summary>
            /// <para>The list of days of the week when probing is executed. Specify the days by using day-of-week codes.</para>
            /// </summary>
            [NameInMap("days")]
            [Validation(Required=false)]
            public List<int?> Days { get; set; }

            /// <summary>
            /// <para>The end time of the custom probing period, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("endHour")]
            [Validation(Required=false)]
            public int? EndHour { get; set; }

            /// <summary>
            /// <para>The start time of the custom probing period, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("startHour")]
            [Validation(Required=false)]
            public int? StartHour { get; set; }

            /// <summary>
            /// <para>The time zone used for the custom probing period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Local</para>
            /// </summary>
            [NameInMap("timeZone")]
            [Validation(Required=false)]
            public string TimeZone { get; set; }

        }

        /// <summary>
        /// <para>The polling interval. For scheduled probing, the unit is determined by the server based on the value. For example, <c>1</c> indicates probing once per minute. For one-time public network probing, you can set this parameter to <c>0</c>. For VPC internal network probing, the interval must be a non-zero value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The unit of the polling interval. <c>min</c> indicates minutes, and <c>ms</c> indicates milliseconds. For scheduled probing, the actual unit is determined by the server based on the value of <c>interval</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>min</para>
        /// </summary>
        [NameInMap("intervalUnit")]
        [Validation(Required=false)]
        public string IntervalUnit { get; set; }

        /// <summary>
        /// <para>The list of detection points used for probing. Each detection point can be specified by city, carrier, and network type.</para>
        /// </summary>
        [NameInMap("ispCities")]
        [Validation(Required=false)]
        public List<CreateSiteMonitorRequestIspCities> IspCities { get; set; }
        public class CreateSiteMonitorRequestIspCities : TeaModel {
            /// <summary>
            /// <para>The code of the city where the detection point is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>379</para>
            /// </summary>
            [NameInMap("city")]
            [Validation(Required=false)]
            public string City { get; set; }

            /// <summary>
            /// <para>The code of the carrier to which the detection point belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("isp")]
            [Validation(Required=false)]
            public string Isp { get; set; }

            /// <summary>
            /// <para>The network type of the detection point.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LASTMILE</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The advanced options corresponding to the probe type. Pass a JSON object string. The options vary depending on <c>taskType</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;http_method&quot;:&quot;get&quot;}</para>
        /// </summary>
        [NameInMap("option")]
        [Validation(Required=false)]
        public string Option { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2y7k4m6n8zq</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The resource tags.</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public List<CreateSiteMonitorRequestTags> Tags { get; set; }
        public class CreateSiteMonitorRequestTags : TeaModel {
            /// <summary>
            /// <para>The key of the cloud resource tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>team</para>
            /// </summary>
            [NameInMap("key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The value corresponding to the cloud resource tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>observability</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The labels of the site monitoring task. Pass a JSON object string consisting of string keys and values. When specifying a workspace, you must provide both <c>workspace</c> and <c>workspace_region</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;service&quot;:&quot;website&quot;}</para>
        /// </summary>
        [NameInMap("taskLabels")]
        [Validation(Required=false)]
        public string TaskLabels { get; set; }

        /// <summary>
        /// <para>The name of the site monitoring task to be created.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>homepage_probe</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The type of probe to execute, such as <c>HTTP</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HTTP</para>
        /// </summary>
        [NameInMap("taskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

        /// <summary>
        /// <para>The network configuration used for VPC internal network probing. When performing internal network probing, you must provide the region, VPC, vSwitch, and security group at the same time.</para>
        /// </summary>
        [NameInMap("vpcConfig")]
        [Validation(Required=false)]
        public CreateSiteMonitorRequestVpcConfig VpcConfig { get; set; }
        public class CreateSiteMonitorRequestVpcConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the Alibaba Cloud region where the VPC resources used for internal network probing are located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The ID of the security group used when connecting to the VPC for internal network probing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-2ze9r5p8k3m7x4n6q2da</para>
            /// </summary>
            [NameInMap("securityGroupId")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <para>The ID of the virtual private cloud (VPC) used for internal network probing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-2ze7m3q9k4n6r8x2p5da</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The ID of the vSwitch used when connecting to the VPC for internal network probing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-2ze8q4n7k2m9p5x6r3ca</para>
            /// </summary>
            [NameInMap("vswitchId")]
            [Validation(Required=false)]
            public string VswitchId { get; set; }

        }

    }

}
