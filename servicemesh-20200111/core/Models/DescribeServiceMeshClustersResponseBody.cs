// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshClustersResponseBody : TeaModel {
        /// <summary>
        /// <para>A list of clusters.</para>
        /// </summary>
        [NameInMap("Clusters")]
        [Validation(Required=false)]
        public List<DescribeServiceMeshClustersResponseBodyClusters> Clusters { get; set; }
        public class DescribeServiceMeshClustersResponseBodyClusters : TeaModel {
            /// <summary>
            /// <para>The domain name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c.com</para>
            /// </summary>
            [NameInMap("ClusterDomain")]
            [Validation(Required=false)]
            public string ClusterDomain { get; set; }

            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c80f45444b3da447da60a911390c2****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The type of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ask</para>
            /// </summary>
            [NameInMap("ClusterType")]
            [Validation(Required=false)]
            public string ClusterType { get; set; }

            /// <summary>
            /// <para>The time when the cluster was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-05-12T15:38:16+08:00</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The error message returned if the cluster is in an abnormal state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fail</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The reason why the data plane cluster cannot be added to the ASM instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>0</c>: The cluster is normal and can be added.</para>
            /// </description></item>
            /// <item><description><para><c>1</c>: You do not have the administrative permissions on the cluster.</para>
            /// </description></item>
            /// <item><description><para><c>2</c>: The cluster and the service mesh are in different VPCs, and no Cloud Enterprise Network (CEN) instance is used to connect them.</para>
            /// </description></item>
            /// <item><description><para><c>3</c>: The CIDR block of the cluster conflicts with that of the service mesh.</para>
            /// </description></item>
            /// <item><description><para><c>4</c>: The cluster has a namespace named istio-system.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ForbiddenFlag")]
            [Validation(Required=false)]
            public long? ForbiddenFlag { get; set; }

            /// <summary>
            /// <para>The detailed reason why the data plane cluster cannot be added to the ASM instance. The value is a JSON string in the following format:</para>
            /// <pre><c>[
            ///   {
            ///     &quot;cluster&quot;: &quot;cdd55bd6e054b4c6ca18ec02614******&quot;,
            ///     &quot;object&quot;: &quot;Pod&quot;,
            ///     &quot;cidr&quot;: &quot;172.16.0.0/24&quot;
            ///   },
            ///   {
            ///     &quot;cluster&quot;: &quot;cfa37fdf7cb1641e1976f8293ac******&quot;,
            ///     &quot;object&quot;: &quot;Pod&quot;,
            ///     &quot;cidr&quot;: &quot;172.16.0.0/24&quot;
            ///   }
            /// ]
            /// </c></pre>
            /// <para>The preceding example indicates that the pod CIDR block <c>172.16.0.0/24</c> of the cluster <c>cdd55bd6e054b4c6ca18ec02614******</c> conflicts with the pod CIDR block <c>172.16.0.0/24</c> of the cluster <c>cfa37fdf7cb1641e1976f8293ac******</c>.</para>
            /// <para>Valid values of <c>object</c>:</para>
            /// <list type="bullet">
            /// <item><description><para><c>Pod</c></para>
            /// </description></item>
            /// <item><description><para><c>Service</c></para>
            /// </description></item>
            /// <item><description><para><c>VSwitch</c></para>
            /// </description></item>
            /// <item><description><para><c>VPC</c></para>
            /// </description></item>
            /// <item><description><para><c>VPC CIDR</c></para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;cluster&quot;:&quot;cdd55bd6e054b4c6ca18ec02614******&quot;, &quot;object&quot;:&quot;Pod&quot;, &quot;cidr&quot;:&quot;172.16.0.0/24&quot;},{&quot;cluster&quot;:&quot;cfa37fdf7cb1641e1976f8293ac******&quot;, &quot;object&quot;:&quot;Pod&quot;, &quot;cidr&quot;:&quot;172.16.0.0/24&quot;}]</para>
            /// </summary>
            [NameInMap("ForbiddenInfo")]
            [Validation(Required=false)]
            public string ForbiddenInfo { get; set; }

            /// <summary>
            /// <para>The name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ask1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the region where the cluster resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The service mesh ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cb8963379255149cb98c8686f274x****</para>
            /// </summary>
            [NameInMap("ServiceMeshId")]
            [Validation(Required=false)]
            public string ServiceMeshId { get; set; }

            /// <summary>
            /// <para>The security group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-bp197668l6iupljy****</para>
            /// </summary>
            [NameInMap("SgId")]
            [Validation(Required=false)]
            public string SgId { get; set; }

            /// <summary>
            /// <para>The status of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>running</c>: The cluster is running.</para>
            /// </description></item>
            /// <item><description><para><c>starting </c>: The cluster is being started.</para>
            /// </description></item>
            /// <item><description><para><c>stopping </c>: The cluster is being stopped.</para>
            /// </description></item>
            /// <item><description><para><c>stopped</c>: The cluster is stopped.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The cluster is in the failed state.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The time when the cluster was last modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-05-12T15:38:16+08:00</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The version number of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1.16.6-aliyun.1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public string Version { get; set; }

            /// <summary>
            /// <para>The virtual private cloud (VPC) ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-8vbrwmt95b4zf6wf7****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The total number of container service clusters in the current region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("NumberOfClusters")]
        [Validation(Required=false)]
        public long? NumberOfClusters { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>31d3a0f0-07ed-4f6e-9004-1804498c****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
