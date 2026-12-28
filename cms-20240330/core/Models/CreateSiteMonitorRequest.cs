// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateSiteMonitorRequest : TeaModel {
        /// <summary>
        /// <para>The address of the monitored object. For HTTP detection, specify an HTTP or HTTPS URL.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com">http://www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("address")]
        [Validation(Required=false)]
        public string Address { get; set; }

        /// <summary>
        /// <para>The detection point group used by the detection task. For example, <c>PC</c> indicates the PC client, and <c>FC</c> indicates internal network detection in a VPC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PC</para>
        /// </summary>
        [NameInMap("agentGroup")]
        [Validation(Required=false)]
        public string AgentGroup { get; set; }

        /// <summary>
        /// <para>The custom detection period. You can set when to perform detection by day of the week, start and end hours, and time zone.</para>
        /// </summary>
        [NameInMap("customSchedule")]
        [Validation(Required=false)]
        public CreateSiteMonitorRequestCustomSchedule CustomSchedule { get; set; }
        public class CreateSiteMonitorRequestCustomSchedule : TeaModel {
            /// <summary>
            /// <para>The list of days of the week to perform detection, specified by using day-of-week codes.</para>
            /// </summary>
            [NameInMap("days")]
            [Validation(Required=false)]
            public List<int?> Days { get; set; }

            /// <summary>
            /// <para>The end time of the custom detection period, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("endHour")]
            [Validation(Required=false)]
            public int? EndHour { get; set; }

            /// <summary>
            /// <para>The start time of the custom detection period, in hours.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("startHour")]
            [Validation(Required=false)]
            public int? StartHour { get; set; }

            /// <summary>
            /// <para>The time zone used for the custom detection period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Local</para>
            /// </summary>
            [NameInMap("timeZone")]
            [Validation(Required=false)]
            public string TimeZone { get; set; }

        }

        /// <summary>
        /// <para>The detection interval. For scheduled detection, the unit is determined based on the numeric value. For example, <c>1</c> indicates detection once per minute. For one-time detection over the public network, you can set this parameter to <c>0</c>. For internal network detection in a VPC, the interval must be a non-zero value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The unit of the detection interval. <c>min</c> indicates minutes, and <c>ms</c> indicates milliseconds. For scheduled detection, the actual unit is determined by the server based on the value of interval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>min</para>
        /// </summary>
        [NameInMap("intervalUnit")]
        [Validation(Required=false)]
        public string IntervalUnit { get; set; }

        /// <summary>
        /// <para>The list of detection points used for detection. Each detection point can be specified by city, carrier, and network type.</para>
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
        /// <para>The advanced options corresponding to the detection type. Specify a JSON object string. The options vary depending on taskType.</para>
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
        /// <para>The labels of the site monitoring task. Specify a JSON object string that consists of string keys and values. When you specify a workspace, you must provide both workspace and workspace_region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;service&quot;:&quot;website&quot;}</para>
        /// </summary>
        [NameInMap("taskLabels")]
        [Validation(Required=false)]
        public string TaskLabels { get; set; }

        /// <summary>
        /// <para>The name of the site monitoring task to create.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>homepage_probe</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The type of detection to perform, such as <c>HTTP</c>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HTTP</para>
        /// </summary>
        [NameInMap("taskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

        /// <summary>
        /// <para>The network configuration used for internal network detection in a VPC. When you perform internal network detection, you must specify the region, VPC, vSwitch, and security group.</para>
        /// </summary>
        [NameInMap("vpcConfig")]
        [Validation(Required=false)]
        public CreateSiteMonitorRequestVpcConfig VpcConfig { get; set; }
        public class CreateSiteMonitorRequestVpcConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the Alibaba Cloud region where the VPC resources used for internal network detection are located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The ID of the security group used when connecting to the VPC for internal network detection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-2ze9r5p8k3m7x4n6q2da</para>
            /// </summary>
            [NameInMap("securityGroupId")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <para>The ID of the virtual private cloud (VPC) used for internal network detection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-2ze7m3q9k4n6r8x2p5da</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The ID of the vSwitch used when connecting to the VPC for internal network detection.</para>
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
