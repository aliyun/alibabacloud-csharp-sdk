// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshAdditionalStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the cluster.</para>
        /// </summary>
        [NameInMap("ClusterStatus")]
        [Validation(Required=false)]
        public DescribeServiceMeshAdditionalStatusResponseBodyClusterStatus ClusterStatus { get; set; }
        public class DescribeServiceMeshAdditionalStatusResponseBodyClusterStatus : TeaModel {
            /// <summary>
            /// <para>The status of the access log project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The project exists.</para>
            /// </description></item>
            /// <item><description><para><c>not_exist</c>: The project does not exist.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("AccessLogProjectStatus")]
            [Validation(Required=false)]
            public string AccessLogProjectStatus { get; set; }

            /// <summary>
            /// <para>The status of the elastic IP address (EIP) that is attached to the API Server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The EIP exists.</para>
            /// </description></item>
            /// <item><description><para><c>not_exist</c>: The EIP does not exist.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// <item><description><para><c>not_in_use</c>: The EIP is not attached to the API Server.</para>
            /// </description></item>
            /// <item><description><para><c>locked</c>: The EIP is locked.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("ApiServerEIPStatus")]
            [Validation(Required=false)]
            public string ApiServerEIPStatus { get; set; }

            /// <summary>
            /// <para>The status of API Server load balancing.</para>
            /// </summary>
            [NameInMap("ApiServerLoadBalancerStatus")]
            [Validation(Required=false)]
            public DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusApiServerLoadBalancerStatus ApiServerLoadBalancerStatus { get; set; }
            public class DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusApiServerLoadBalancerStatus : TeaModel {
                /// <summary>
                /// <para>Indicates whether the SLB instance is locked. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance is locked.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance is not locked.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Locked")]
                [Validation(Required=false)]
                public bool? Locked { get; set; }

                /// <summary>
                /// <para>The billing method of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>PrePay</c>: subscription</para>
                /// </description></item>
                /// <item><description><para><c>PayOnDemand</c>: pay-as-you-go</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PrePay</para>
                /// </summary>
                [NameInMap("PayType")]
                [Validation(Required=false)]
                public string PayType { get; set; }

                /// <summary>
                /// <para>Indicates whether the SLB instance is reused. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance is reused.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance is not reused.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Reused")]
                [Validation(Required=false)]
                public bool? Reused { get; set; }

                /// <summary>
                /// <para>The status of the number of backend servers of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>too_much</c>: The number of backend servers is greater than expected.</para>
                /// </description></item>
                /// <item><description><para><c>num_exact</c>: The number of backend servers is as expected.</para>
                /// </description></item>
                /// <item><description><para><c>too_little</c>: The number of backend servers is less than expected.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>num_exact</para>
                /// </summary>
                [NameInMap("SLBBackEndServerNumStatus")]
                [Validation(Required=false)]
                public string SLBBackEndServerNumStatus { get; set; }

                /// <summary>
                /// <para>The status of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>exist</c>: The SLB instance exists.</para>
                /// </description></item>
                /// <item><description><para><c>not_exist</c>: The SLB instance does not exist.</para>
                /// </description></item>
                /// <item><description><para><c>conflict</c>: A conflict is detected.</para>
                /// </description></item>
                /// <item><description><para><c>failed</c>: The check failed.</para>
                /// </description></item>
                /// <item><description><para><c>time_out</c>: The check timed out.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>exist</para>
                /// </summary>
                [NameInMap("SLBExistStatus")]
                [Validation(Required=false)]
                public string SLBExistStatus { get; set; }

            }

            /// <summary>
            /// <para>The status of the audit log project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The project exists.</para>
            /// </description></item>
            /// <item><description><para><c>not exist</c>: The project does not exist.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("AuditProjectStatus")]
            [Validation(Required=false)]
            public string AuditProjectStatus { get; set; }

            /// <summary>
            /// <para>The status of the EIP for the canary release version of Pilot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("CanaryPilotEIPStatus")]
            [Validation(Required=false)]
            public string CanaryPilotEIPStatus { get; set; }

            /// <summary>
            /// <para>The status of Pilot load balancing for the canary release version.</para>
            /// </summary>
            [NameInMap("CanaryPilotLoadBalancerStatus")]
            [Validation(Required=false)]
            public DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusCanaryPilotLoadBalancerStatus CanaryPilotLoadBalancerStatus { get; set; }
            public class DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusCanaryPilotLoadBalancerStatus : TeaModel {
                /// <summary>
                /// <para>Indicates whether the SLB instance has a financial lock. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance has a financial lock.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance does not have a financial lock.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Locked")]
                [Validation(Required=false)]
                public bool? Locked { get; set; }

                /// <summary>
                /// <para>The billing method of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>PrePay</c>: subscription</para>
                /// </description></item>
                /// <item><description><para><c>PayOnDemand</c> (default): pay-as-you-go</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PayOnDemand</para>
                /// </summary>
                [NameInMap("PayType")]
                [Validation(Required=false)]
                public string PayType { get; set; }

                /// <summary>
                /// <para>Indicates whether the SLB instance is reused. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance is reused. A listener that is not for the service mesh is detected on the SLB instance.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance is not reused.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Reused")]
                [Validation(Required=false)]
                public bool? Reused { get; set; }

                /// <summary>
                /// <para>The status of the number of backend servers of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>num_exact</c>: The number is as expected.</para>
                /// </description></item>
                /// <item><description><para><c>too_much</c>: The number of backend servers is too large.</para>
                /// </description></item>
                /// <item><description><para><c>too_little</c>: The number of backend servers is too small.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>num_exact</para>
                /// </summary>
                [NameInMap("SLBBackEndServerNumStatus")]
                [Validation(Required=false)]
                public string SLBBackEndServerNumStatus { get; set; }

                /// <summary>
                /// <para>Indicates whether the SLB instance exists. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>exist</c>: The SLB instance exists.</para>
                /// </description></item>
                /// <item><description><para><c>not_exist</c>: The SLB instance does not exist.</para>
                /// </description></item>
                /// <item><description><para><c>time_out</c>: A timeout occurred when obtaining the status.</para>
                /// </description></item>
                /// <item><description><para><c>failed</c>: The instance is invalid.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>exist</para>
                /// </summary>
                [NameInMap("SLBExistStatus")]
                [Validation(Required=false)]
                public string SLBExistStatus { get; set; }

            }

            /// <summary>
            /// <para>The status of the control plane log project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The project exists.</para>
            /// </description></item>
            /// <item><description><para><c>not_exist</c>: The project does not exist.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("ControlPlaneProjectStatus")]
            [Validation(Required=false)]
            public string ControlPlaneProjectStatus { get; set; }

            /// <summary>
            /// <para>The Logtail installation status of each data plane cluster.</para>
            /// </summary>
            [NameInMap("LogtailStatusRecord")]
            [Validation(Required=false)]
            public Dictionary<string, object> LogtailStatusRecord { get; set; }

            /// <summary>
            /// <para>The status of the EIP that is attached to Pilot. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The EIP exists.</para>
            /// </description></item>
            /// <item><description><para><c>not_exist</c>: The EIP does not exist.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// <item><description><para><c>not_in_use</c>: The EIP is not attached to the API Server.</para>
            /// </description></item>
            /// <item><description><para><c>locked</c>: The EIP is locked.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>exist</para>
            /// </summary>
            [NameInMap("PilotEIPStatus")]
            [Validation(Required=false)]
            public string PilotEIPStatus { get; set; }

            /// <summary>
            /// <para>The status of Pilot load balancing.</para>
            /// </summary>
            [NameInMap("PilotLoadBalancerStatus")]
            [Validation(Required=false)]
            public DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusPilotLoadBalancerStatus PilotLoadBalancerStatus { get; set; }
            public class DescribeServiceMeshAdditionalStatusResponseBodyClusterStatusPilotLoadBalancerStatus : TeaModel {
                /// <summary>
                /// <para>Indicates whether the SLB instance is locked. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance is locked.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance is not locked.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Locked")]
                [Validation(Required=false)]
                public bool? Locked { get; set; }

                /// <summary>
                /// <para>The billing method of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>PrePay</c>: subscription</para>
                /// </description></item>
                /// <item><description><para><c>PayOnDemand</c>: pay-as-you-go</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PayOnDemand</para>
                /// </summary>
                [NameInMap("PayType")]
                [Validation(Required=false)]
                public string PayType { get; set; }

                /// <summary>
                /// <para>Indicates whether the SLB instance is reused. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>true</c>: The SLB instance is reused.</para>
                /// </description></item>
                /// <item><description><para><c>false</c>: The SLB instance is not reused.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Reused")]
                [Validation(Required=false)]
                public bool? Reused { get; set; }

                /// <summary>
                /// <para>The status of the number of backend servers of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>too_much</c>: The number of backend servers is greater than expected.</para>
                /// </description></item>
                /// <item><description><para><c>num_exact</c>: The number of backend servers is as expected.</para>
                /// </description></item>
                /// <item><description><para><c>too_little</c>: The number of backend servers is less than expected.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>num_exact</para>
                /// </summary>
                [NameInMap("SLBBackEndServerNumStatus")]
                [Validation(Required=false)]
                public string SLBBackEndServerNumStatus { get; set; }

                /// <summary>
                /// <para>The status of the SLB instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><c>exist</c>: The SLB instance exists.</para>
                /// </description></item>
                /// <item><description><para><c>not_exist</c>: The SLB instance does not exist.</para>
                /// </description></item>
                /// <item><description><para><c>conflict</c>: A conflict is detected.</para>
                /// </description></item>
                /// <item><description><para><c>failed</c>: The check failed.</para>
                /// </description></item>
                /// <item><description><para><c>time_out</c>: The check timed out.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>exist</para>
                /// </summary>
                [NameInMap("SLBExistStatus")]
                [Validation(Required=false)]
                public string SLBExistStatus { get; set; }

            }

            /// <summary>
            /// <para>The status of the RAM OAuth application that is integrated with the service mesh topology. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>exist</c>: The application exists.</para>
            /// </description></item>
            /// <item><description><para><c>reused</c>: The application is reused.</para>
            /// </description></item>
            /// <item><description><para><c>not_exist</c>: The application does not exist.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>reused</para>
            /// </summary>
            [NameInMap("RAMApplicationStatus")]
            [Validation(Required=false)]
            public string RAMApplicationStatus { get; set; }

            /// <summary>
            /// <para>The reuse status of the service mesh security group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>reused</c>: The security group is reused.</para>
            /// </description></item>
            /// <item><description><para><c>not_reused</c>: The security group is not reused.</para>
            /// </description></item>
            /// <item><description><para><c>failed</c>: The check failed.</para>
            /// </description></item>
            /// <item><description><para><c>time_out</c>: The check timed out.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>reused</para>
            /// </summary>
            [NameInMap("SgStatus")]
            [Validation(Required=false)]
            public string SgStatus { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11fd0027-c27e-41bb-a565-75583054****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
