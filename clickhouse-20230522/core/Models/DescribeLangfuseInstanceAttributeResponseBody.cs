// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Clickhouse20230522.Models
{
    public class DescribeLangfuseInstanceAttributeResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeLangfuseInstanceAttributeResponseBodyData Data { get; set; }
        public class DescribeLangfuseInstanceAttributeResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the associated AI gateway instance. The format is cgw- followed by 16 hexadecimal characters. If no AI gateway is associated, an empty value is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cgw-3f7a1c9e2b4d6058</para>
            /// </summary>
            [NameInMap("AiGatewayInstanceName")]
            [Validation(Required=false)]
            public string AiGatewayInstanceName { get; set; }

            /// <summary>
            /// <para>The billing method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>POSTPAY</para>
            /// </summary>
            [NameInMap("ChargeType")]
            [Validation(Required=false)]
            public string ChargeType { get; set; }

            /// <summary>
            /// <para>The name of the ApsaraDB for ClickHouse database used by Langfuse.</para>
            /// 
            /// <b>Example:</b>
            /// <para>langfuse</para>
            /// </summary>
            [NameInMap("ClickhouseDatabase")]
            [Validation(Required=false)]
            public string ClickhouseDatabase { get; set; }

            /// <summary>
            /// <para>The ID of the ApsaraDB for ClickHouse instance used by the Langfuse instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cc-abcd1234</para>
            /// </summary>
            [NameInMap("ClickhouseInstanceId")]
            [Validation(Required=false)]
            public string ClickhouseInstanceId { get; set; }

            /// <summary>
            /// <para>The type of the ApsaraDB for ClickHouse instance used by Langfuse, such as Enterprise Edition or Community Edition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>enterprise</para>
            /// </summary>
            [NameInMap("ClickhouseInstanceType")]
            [Validation(Required=false)]
            public string ClickhouseInstanceType { get; set; }

            /// <summary>
            /// <para>The creation time of the cluster. Format: yyyy-MM-ddTHH:mm:ssZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-09-14T08:14:48Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cc-bp100p4q1g9z3****</para>
            /// </summary>
            [NameInMap("DBInstanceId")]
            [Validation(Required=false)]
            public string DBInstanceId { get; set; }

            /// <summary>
            /// <para>The zone deployment status of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>single_az: The server is deployed to the primary zone specified by ZoneId.</description></item>
            /// <item><description>multi_az: The server is deployed to multiple zones specified by MultiZones.</description></item>
            /// </list>
            /// <para>The keeper is always deployed to multiple zones specified by MultiZones.</para>
            /// 
            /// <b>Example:</b>
            /// <para>single_az</para>
            /// </summary>
            [NameInMap("DeploySchema")]
            [Validation(Required=false)]
            public string DeploySchema { get; set; }

            /// <summary>
            /// <para>The cluster description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cluster test</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Specifies whether registration through the Langfuse UI is disabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Registration is disabled.</description></item>
            /// <item><description>false: Registration is allowed.
            /// If this parameter is not specified, false is returned.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("DisableSignup")]
            [Validation(Required=false)]
            public bool? DisableSignup { get; set; }

            /// <summary>
            /// <para>Specifies whether logon with a username and password is disabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Logon with a username and password is disabled.</description></item>
            /// <item><description>false: Logon with a username and password is allowed.
            /// If this parameter is not specified, false is returned. After logon with a username and password is disabled, users can only log on through SSO.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("DisableUsernamePassword")]
            [Validation(Required=false)]
            public bool? DisableUsernamePassword { get; set; }

            /// <summary>
            /// <para>The engine type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>clickhouse</para>
            /// </summary>
            [NameInMap("Engine")]
            [Validation(Required=false)]
            public string Engine { get; set; }

            /// <summary>
            /// <para>The DPI engine version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23.8</para>
            /// </summary>
            [NameInMap("EngineVersion")]
            [Validation(Required=false)]
            public string EngineVersion { get; set; }

            /// <summary>
            /// <para>The expiration time of the cluster. Format: yyyy-MM-ddTHH:mm:ssZ.</para>
            /// <remarks>
            /// <para>For pay-as-you-go clusters, no expiration time is available and an empty value is returned.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2024-04-17T08:14:48Z</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public string ExpireTime { get; set; }

            /// <summary>
            /// <para>The instance class. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>enterprise: Enterprise Edition.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enterprise</para>
            /// </summary>
            [NameInMap("InstanceClass")]
            [Validation(Required=false)]
            public string InstanceClass { get; set; }

            /// <summary>
            /// <para>The latest minor engine version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23.8.1.41495_6</para>
            /// </summary>
            [NameInMap("LatestEngineMinorVersion")]
            [Validation(Required=false)]
            public string LatestEngineMinorVersion { get; set; }

            /// <summary>
            /// <para>The lock mode of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("LockMode")]
            [Validation(Required=false)]
            public string LockMode { get; set; }

            /// <summary>
            /// <para>The reason why the cluster is locked.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nolock</para>
            /// </summary>
            [NameInMap("LockReason")]
            [Validation(Required=false)]
            public string LockReason { get; set; }

            /// <summary>
            /// <para>The type of the logon access endpoint, which determines whether the public endpoint or the VPC internal endpoint is used as the base URL for SSO callbacks. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>public: The public endpoint.</description></item>
            /// <item><description>vpc: The VPC internal endpoint.
            /// If this parameter is not specified, public is returned.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>public</para>
            /// </summary>
            [NameInMap("LoginEndpointType")]
            [Validation(Required=false)]
            public string LoginEndpointType { get; set; }

            /// <summary>
            /// <para>The end time of the maintenance window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12:00Z</para>
            /// </summary>
            [NameInMap("MaintainEndTime")]
            [Validation(Required=false)]
            public string MaintainEndTime { get; set; }

            /// <summary>
            /// <para>The start time of the maintenance window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11:00Z</para>
            /// </summary>
            [NameInMap("MaintainStartTime")]
            [Validation(Required=false)]
            public string MaintainStartTime { get; set; }

            /// <summary>
            /// <para>The multi-zone information.</para>
            /// </summary>
            [NameInMap("MultiZones")]
            [Validation(Required=false)]
            public List<DescribeLangfuseInstanceAttributeResponseBodyDataMultiZones> MultiZones { get; set; }
            public class DescribeLangfuseInstanceAttributeResponseBodyDataMultiZones : TeaModel {
                /// <summary>
                /// <para>The vSwitch ID.</para>
                /// </summary>
                [NameInMap("VSwitchIds")]
                [Validation(Required=false)]
                public List<string> VSwitchIds { get; set; }

                /// <summary>
                /// <para>The zone ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou-h</para>
                /// </summary>
                [NameInMap("ZoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

            }

            /// <summary>
            /// <para>The number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("NodeCount")]
            [Validation(Required=false)]
            public long? NodeCount { get; set; }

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
            /// <para>The resource group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmzygvt54****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The instance status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACTIVATION</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The scheduled switchover time for the upgrade last requested by calling UpgradeLangfuseMinorVersion. Format: yyyy-MM-ddTHH:mm:ssZ (UTC). If no upgrade is scheduled, an empty value is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-10T05:00:00Z</para>
            /// </summary>
            [NameInMap("UpgradeSwitchTime")]
            [Validation(Required=false)]
            public string UpgradeSwitchTime { get; set; }

            /// <summary>
            /// <para>The vSwitch ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsw-uf67ij56zm9x4uc6hmilg</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <para>The ID of the virtual private cloud (VPC).</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-wz9duj8xd6r1gzhsg*****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-h</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2FED790E-FB61-4721-8C1C-07C627FA5A19</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
