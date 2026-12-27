// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class DescribeOpenSearchInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public DescribeOpenSearchInfoResponseBodyAccessDeniedDetail AccessDeniedDetail { get; set; }
        public class DescribeOpenSearchInfoResponseBodyAccessDeniedDetail : TeaModel {
            /// <summary>
            /// <para>The authentication action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polardbx:DescribeOpenSearchInfo</para>
            /// </summary>
            [NameInMap("AuthAction")]
            [Validation(Required=false)]
            public string AuthAction { get; set; }

            /// <summary>
            /// <para>The identity used for authentication in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sample RAM user</para>
            /// </summary>
            [NameInMap("AuthPrincipalDisplayName")]
            [Validation(Required=false)]
            public string AuthPrincipalDisplayName { get; set; }

            /// <summary>
            /// <para>The owner ID of the authentication principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>111</para>
            /// </summary>
            [NameInMap("AuthPrincipalOwnerId")]
            [Validation(Required=false)]
            public string AuthPrincipalOwnerId { get; set; }

            /// <summary>
            /// <para>The type of the authentication principal.</para>
            /// 
            /// <b>Example:</b>
            /// <para>222</para>
            /// </summary>
            [NameInMap("AuthPrincipalType")]
            [Validation(Required=false)]
            public string AuthPrincipalType { get; set; }

            /// <summary>
            /// <para>The diagnostic information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AQEAAAAAaKPfwjY0MzMyODRGLUZCQkQtNTA1RS04MUUxLTc5NTkzODk2MUIzMg==</para>
            /// </summary>
            [NameInMap("EncodedDiagnosticMessage")]
            [Validation(Required=false)]
            public string EncodedDiagnosticMessage { get; set; }

            /// <summary>
            /// <para>The type of the missing permission.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ImplicitDeny</para>
            /// </summary>
            [NameInMap("NoPermissionType")]
            [Validation(Required=false)]
            public string NoPermissionType { get; set; }

            /// <summary>
            /// <para>The policy type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIORITY</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

        }

        /// <summary>
        /// <para>The returned result set.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeOpenSearchInfoResponseBodyData Data { get; set; }
        public class DescribeOpenSearchInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The instance information.</para>
            /// </summary>
            [NameInMap("Instance")]
            [Validation(Required=false)]
            public DescribeOpenSearchInfoResponseBodyDataInstance Instance { get; set; }
            public class DescribeOpenSearchInfoResponseBodyDataInstance : TeaModel {
                /// <summary>
                /// <para>The billing method of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PostPaid</para>
                /// </summary>
                [NameInMap("ChargeType")]
                [Validation(Required=false)]
                public string ChargeType { get; set; }

                /// <summary>
                /// <para>The OpenSearch compatible version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2.0</para>
                /// </summary>
                [NameInMap("CompatibleVersion")]
                [Validation(Required=false)]
                public string CompatibleVersion { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-02-17T02:00:20Z</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public string CreateTime { get; set; }

                /// <summary>
                /// <para>The zone deployment mode of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>single-az</para>
                /// </summary>
                [NameInMap("DeployMode")]
                [Validation(Required=false)]
                public string DeployMode { get; set; }

                /// <summary>
                /// <para>The engine version of the Search instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3.7</para>
                /// </summary>
                [NameInMap("EngineVersion")]
                [Validation(Required=false)]
                public string EngineVersion { get; set; }

                /// <summary>
                /// <para>The expiration time of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2027-02-17T02:00:20Z</para>
                /// </summary>
                [NameInMap("ExpireTime")]
                [Validation(Required=false)]
                public string ExpireTime { get; set; }

                /// <summary>
                /// <para>The ID of the Search instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pxs-bjr1a2b3c4d5e6</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The name of the Search instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>search-demo</para>
                /// </summary>
                [NameInMap("InstanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>The network type of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>VPC</para>
                /// </summary>
                [NameInMap("NetType")]
                [Validation(Required=false)]
                public string NetType { get; set; }

                /// <summary>
                /// <para>The region ID of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-beijing</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The ID of the resource group to which the Search instance belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rg-acfmw3k9q2hn7va</para>
                /// </summary>
                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>The instance status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Running</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The time when the instance was last updated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-09-02T16:01:51Z</para>
                /// </summary>
                [NameInMap("UpdateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

                /// <summary>
                /// <para>The ID of the virtual private cloud (VPC) where the access endpoint resides.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-2ze99u5upo8zxyf5dlfl5</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                /// <summary>
                /// <para>The vSwitch ID. This parameter is required when you create a DRDS instance of the VPC network type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-2zes4ojp6ygziyvq3vhd2</para>
                /// </summary>
                [NameInMap("VswitchId")]
                [Validation(Required=false)]
                public string VswitchId { get; set; }

            }

            /// <summary>
            /// <para>The specifications.</para>
            /// </summary>
            [NameInMap("Spec")]
            [Validation(Required=false)]
            public DescribeOpenSearchInfoResponseBodyDataSpec Spec { get; set; }
            public class DescribeOpenSearchInfoResponseBodyDataSpec : TeaModel {
                /// <summary>
                /// <para>The number of coordinator nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("CoordinatorNodeCount")]
                [Validation(Required=false)]
                public int? CoordinatorNodeCount { get; set; }

                /// <summary>
                /// <para>The number of CPU cores per coordinator node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("CoordinatorNodeCpu")]
                [Validation(Required=false)]
                public int? CoordinatorNodeCpu { get; set; }

                /// <summary>
                /// <para>Specifies whether coordinator nodes are enabled.</para>
                /// </summary>
                [NameInMap("CoordinatorNodeEnabled")]
                [Validation(Required=false)]
                public bool? CoordinatorNodeEnabled { get; set; }

                /// <summary>
                /// <para>The memory size per coordinator node, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16</para>
                /// </summary>
                [NameInMap("CoordinatorNodeMemoryGB")]
                [Validation(Required=false)]
                public int? CoordinatorNodeMemoryGB { get; set; }

                /// <summary>
                /// <para>The number of data nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("DataNodeCount")]
                [Validation(Required=false)]
                public int? DataNodeCount { get; set; }

                /// <summary>
                /// <para>The number of CPU cores per data node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("DataNodeCpu")]
                [Validation(Required=false)]
                public int? DataNodeCpu { get; set; }

                /// <summary>
                /// <para>The memory size per data node, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>32</para>
                /// </summary>
                [NameInMap("DataNodeMemoryGB")]
                [Validation(Required=false)]
                public int? DataNodeMemoryGB { get; set; }

                /// <summary>
                /// <para>The number of dedicated master nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MasterNodeCount")]
                [Validation(Required=false)]
                public int? MasterNodeCount { get; set; }

                /// <summary>
                /// <para>The number of CPU cores per dedicated master node.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("MasterNodeCpu")]
                [Validation(Required=false)]
                public int? MasterNodeCpu { get; set; }

                /// <summary>
                /// <para>Specifies whether dedicated master nodes are enabled.</para>
                /// </summary>
                [NameInMap("MasterNodeEnabled")]
                [Validation(Required=false)]
                public bool? MasterNodeEnabled { get; set; }

                /// <summary>
                /// <para>The memory size per dedicated master node, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16</para>
                /// </summary>
                [NameInMap("MasterNodeMemoryGB")]
                [Validation(Required=false)]
                public int? MasterNodeMemoryGB { get; set; }

                /// <summary>
                /// <para>The number of replicas.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("ReplicaCount")]
                [Validation(Required=false)]
                public int? ReplicaCount { get; set; }

                /// <summary>
                /// <para>The storage space per data node, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>500</para>
                /// </summary>
                [NameInMap("StorageSizeGB")]
                [Validation(Required=false)]
                public int? StorageSizeGB { get; set; }

                /// <summary>
                /// <para>The storage type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_auto</para>
                /// </summary>
                [NameInMap("StorageType")]
                [Validation(Required=false)]
                public string StorageType { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>173CA69A-3513-591D-8A09-C1EA37CBE2D9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
