// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeNetworkChannelResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of network channels.</para>
        /// </summary>
        [NameInMap("ChannelInfos")]
        [Validation(Required=false)]
        public List<DescribeNetworkChannelResponseBodyChannelInfos> ChannelInfos { get; set; }
        public class DescribeNetworkChannelResponseBodyChannelInfos : TeaModel {
            /// <summary>
            /// <para>The channel name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ch4</para>
            /// </summary>
            [NameInMap("ChannelName")]
            [Validation(Required=false)]
            public string ChannelName { get; set; }

            /// <summary>
            /// <para>The channel status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Active: Available.</description></item>
            /// <item><description>NeedRebuild: The channel is currently unavailable and needs to be rebuilt. Solution: Call CreateNetworkChannel with the same name and set RebuildIfExists to true to rebuild the channel in place. If the channel cannot be rebuilt in place, delete the channel and recreate it with all parameters.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("ChannelStatus")]
            [Validation(Required=false)]
            public string ChannelStatus { get; set; }

            /// <summary>
            /// <para>The name of the source instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pc-*************</para>
            /// </summary>
            [NameInMap("DBClusterId")]
            [Validation(Required=false)]
            public string DBClusterId { get; set; }

            /// <summary>
            /// <para>The ID of the reverse endpoint anchored by the reverse access link of the network channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ep-2z********</para>
            /// </summary>
            [NameInMap("EndpointId")]
            [Validation(Required=false)]
            public string EndpointId { get; set; }

            /// <summary>
            /// <para>The ID of the elastic network interface controller (NIC) used by the reverse access link of the network channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eni-2z******</para>
            /// </summary>
            [NameInMap("EniId")]
            [Validation(Required=false)]
            public string EniId { get; set; }

            /// <summary>
            /// <para>The remarks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test update</para>
            /// </summary>
            [NameInMap("Notes")]
            [Validation(Required=false)]
            public string Notes { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The name of the target instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pc-*************</para>
            /// </summary>
            [NameInMap("TargetDBClusterId")]
            [Validation(Required=false)]
            public string TargetDBClusterId { get; set; }

            /// <summary>
            /// <para>The IP address of the target instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>33.<em>.</em>.240</para>
            /// </summary>
            [NameInMap("TargetIp")]
            [Validation(Required=false)]
            public string TargetIp { get; set; }

            /// <summary>
            /// <para>The port of the target instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3389</para>
            /// </summary>
            [NameInMap("TargetPort")]
            [Validation(Required=false)]
            public string TargetPort { get; set; }

            /// <summary>
            /// <para>The target instance type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polardb_for_postgresql</para>
            /// </summary>
            [NameInMap("TargetType")]
            [Validation(Required=false)]
            public string TargetType { get; set; }

            /// <summary>
            /// <para>The ID of the VPC where the access endpoint resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-2ze13g2c6j7j2jl*******</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>925B84D9-CA72-432C-95CF-738C22******</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
