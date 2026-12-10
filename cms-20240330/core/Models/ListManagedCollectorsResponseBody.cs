// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListManagedCollectorsResponseBody : TeaModel {
        /// <summary>
        /// <para>The query results on the current page. To query the next page, use the nextToken value in the response.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListManagedCollectorsResponseBodyItems> Items { get; set; }
        public class ListManagedCollectorsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>Indicates whether the current active configuration references and enables the platform ARMS trace exporter. A value of true indicates that the exporter is enabled. A value of false indicates that the exporter is disabled. This value does not indicate whether the target workspace has successfully received and stored the data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("armsExportEnabled")]
            [Validation(Required=false)]
            public bool? ArmsExportEnabled { get; set; }

            /// <summary>
            /// <para>The identity of the managed Collector instance. This value is returned by the create operation. Use the same instance identity for query, update, and delete operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc-0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("collectorId")]
            [Validation(Required=false)]
            public string CollectorId { get; set; }

            /// <summary>
            /// <para>The open-source version number of the Collector. Valid values are returned by the ListManagedCollectorRuntimeVersions operation in the current region. When switching versions, submit the complete configYaml that matches the target version at the same time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.165.0</para>
            /// </summary>
            [NameInMap("collectorVersion")]
            [Validation(Required=false)]
            public string CollectorVersion { get; set; }

            /// <summary>
            /// <para>The active native YAML configuration provided by the customer. This is returned only by the GetManagedCollector operation when includeConfig is set to true and an active configuration exists. List queries do not return the configuration content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>receivers:\n  otlp:\n    protocols:\n      grpc: {}\n      http: {}\nprocessors:\n  batch: {}\nservice:\n  pipelines:\n    traces:\n      receivers: [otlp]\n      processors: [batch]\n      exporters: [otlp_grpc/arms]\n</para>
            /// </summary>
            [NameInMap("configYaml")]
            [Validation(Required=false)]
            public string ConfigYaml { get; set; }

            /// <summary>
            /// <para>The private access address, protocol ports, and TLS server name provided by the instance to the customer VPC.</para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public ListManagedCollectorsResponseBodyItemsEndpoint Endpoint { get; set; }
            public class ListManagedCollectorsResponseBodyItemsEndpoint : TeaModel {
                /// <summary>
                /// <para>The private OTLP access address of the instance, which can be a private IP address or a domain name. The client uses this value and the protocol ports in ports to establish a connection. The actual address is subject to the value returned by the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.1.10</para>
                /// </summary>
                [NameInMap("host")]
                [Validation(Required=false)]
                public string Host { get; set; }

                /// <summary>
                /// <para>The mapping from enabled OTLP protocols to TCP port numbers. The grpc protocol corresponds to port 4317, and the http protocol corresponds to port 4318.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;grpc&quot;:4317,&quot;http&quot;:4318}</para>
                /// </summary>
                [NameInMap("ports")]
                [Validation(Required=false)]
                public Dictionary<string, long?> Ports { get; set; }

                /// <summary>
                /// <para>The server name used by the client to validate the TLS certificate of the receiver. This is used in conjunction with the private access address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>collector.example.com</para>
                /// </summary>
                [NameInMap("tlsServerName")]
                [Validation(Required=false)]
                public string TlsServerName { get; set; }

            }

            /// <summary>
            /// <para>The accepted revision, processing result, and desensitized reason for the latest runtime configuration change.</para>
            /// </summary>
            [NameInMap("lastChange")]
            [Validation(Required=false)]
            public ListManagedCollectorsResponseBodyItemsLastChange LastChange { get; set; }
            public class ListManagedCollectorsResponseBodyItemsLastChange : TeaModel {
                /// <summary>
                /// <para>The reason for the result or the desensitized diagnostic information. This field can be empty if no diagnostic reason is available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ConfigurationRestored</para>
                /// </summary>
                [NameInMap("reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

                /// <summary>
                /// <para>The result of the latest runtime configuration change. Valid values: Pending, Succeeded, and Failed. If the instance has rolled back to the previous version and continues to run, the result of the failed change remains Failed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Succeeded</para>
                /// </summary>
                [NameInMap("result")]
                [Validation(Required=false)]
                public string Result { get; set; }

                /// <summary>
                /// <para>The instance revision number, which indicates the revision of instance changes accepted by the control plane. When updating the instance, pass the current value obtained from a query to expectedVersion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("revision")]
                [Validation(Required=false)]
                public long? Revision { get; set; }

            }

            /// <summary>
            /// <para>The name of the managed Collector instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production-otel-collector</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The customer VPC, vSwitch, security group, OTLP receiving protocols, and TLS credential references used by the instance.</para>
            /// </summary>
            [NameInMap("network")]
            [Validation(Required=false)]
            public ListManagedCollectorsResponseBodyItemsNetwork Network { get; set; }
            public class ListManagedCollectorsResponseBodyItemsNetwork : TeaModel {
                /// <summary>
                /// <para>The set of enabled OTLP receiving protocols. Valid values include grpc and http, which correspond to ports 4317 and 4318, respectively.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;grpc&quot;, &quot;http&quot;]</para>
                /// </summary>
                [NameInMap("protocols")]
                [Validation(Required=false)]
                public List<string> Protocols { get; set; }

                /// <summary>
                /// <para>The resource profile for running the Collector. Currently, only standard is supported. If omitted, the platform standard profile is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>standard</para>
                /// </summary>
                [NameInMap("resourceProfile")]
                [Validation(Required=false)]
                public string ResourceProfile { get; set; }

                /// <summary>
                /// <para>The ID of the security group in the customer VPC. It must belong to the specified vpcId and have appropriate network rules configured based on the receiving protocols and access sources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("securityGroupId")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                /// <summary>
                /// <para>The reference name of the authorized mutual TLS credentials for the OTLP receiver. Use a reference that can be resolved by the platform. Do not submit the certificate or private key content in this parameter.</para>
                /// 
                /// <b>Example:</b>
                /// <para>collector-tls</para>
                /// </summary>
                [NameInMap("tlsSecretRef")]
                [Validation(Required=false)]
                public string TlsSecretRef { get; set; }

                /// <summary>
                /// <para>The ID of the vSwitch in the customer VPC. This vSwitch is used to allocate network interface addresses for accessing the customer network. It must belong to the specified vpcId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("vSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <para>The ID of the virtual private cloud (VPC). The VPC must be the same as the VPC to which the vSwitch and security group belong, and the region must be the same as the region of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

            /// <summary>
            /// <para>The Alibaba Cloud region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The instance revision number, which indicates the revision of instance changes accepted by the control plane. When updating the instance, pass the current value obtained from a query to expectedVersion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>Instance status of the instance. Valid values: Creating, Running, Updating, Failed, Deleting, and Deleted. Instance status after an operation is accepted does not indicate that the asynchronous deployment or cleanup is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The configuration or result of delivering Collector self-monitoring logs and metrics to the customer Simple Log Service (SLS) project.</para>
            /// </summary>
            [NameInMap("telemetry")]
            [Validation(Required=false)]
            public ListManagedCollectorsResponseBodyItemsTelemetry Telemetry { get; set; }
            public class ListManagedCollectorsResponseBodyItemsTelemetry : TeaModel {
                /// <summary>
                /// <para>Specifies whether to deliver Collector self-monitoring logs and metrics to the specified customer SLS project. A value of true indicates that the delivery is enabled. A value of false indicates that the delivery is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The target storage, status, success time, and diagnostic reason for self-monitoring log delivery.</para>
                /// </summary>
                [NameInMap("logs")]
                [Validation(Required=false)]
                public ListManagedCollectorsResponseBodyItemsTelemetryLogs Logs { get; set; }
                public class ListManagedCollectorsResponseBodyItemsTelemetryLogs : TeaModel {
                    /// <summary>
                    /// <para>The self-monitoring delivery status. Valid values: Disabled, Pending, Active, and Failed. The time of the latest successful delivery is separately indicated by lastDeliveredAt.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Active</para>
                    /// </summary>
                    [NameInMap("deliveryStatus")]
                    [Validation(Required=false)]
                    public string DeliveryStatus { get; set; }

                    /// <summary>
                    /// <para>The time when data was last successfully delivered, in UTC ISO 8601 format, such as 2026-12-10T02:00:00Z. This field can be empty if no successful delivery has been observed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-10T02:00:00Z</para>
                    /// </summary>
                    [NameInMap("lastDeliveredAt")]
                    [Validation(Required=false)]
                    public string LastDeliveredAt { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason why self-monitoring delivery has not succeeded or failed. This field can be empty during normal delivery.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WaitingForLogSample</para>
                    /// </summary>
                    [NameInMap("reason")]
                    [Validation(Required=false)]
                    public string Reason { get; set; }

                    /// <summary>
                    /// <para>The name of the target store maintained by the platform in the specified customer project. The store is a Logstore for logs and a MetricStore for metrics. The actual value returned prevails.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>managed-collector-logs-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("store")]
                    [Validation(Required=false)]
                    public string Store { get; set; }

                }

                /// <summary>
                /// <para>The target storage, status, success time, and diagnostic reason for the delivery of monitoring metrics for self-monitoring.</para>
                /// </summary>
                [NameInMap("metrics")]
                [Validation(Required=false)]
                public ListManagedCollectorsResponseBodyItemsTelemetryMetrics Metrics { get; set; }
                public class ListManagedCollectorsResponseBodyItemsTelemetryMetrics : TeaModel {
                    /// <summary>
                    /// <para>The self-monitoring delivery status. Valid values: Disabled, Pending, Active, and Failed. The time of the latest successful delivery is separately indicated by lastDeliveredAt.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Active</para>
                    /// </summary>
                    [NameInMap("deliveryStatus")]
                    [Validation(Required=false)]
                    public string DeliveryStatus { get; set; }

                    /// <summary>
                    /// <para>The time when data was last successfully delivered, in UTC ISO 8601 format, such as 2026-12-10T02:00:00Z. This field can be empty if no successful delivery has been observed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-10T02:00:00Z</para>
                    /// </summary>
                    [NameInMap("lastDeliveredAt")]
                    [Validation(Required=false)]
                    public string LastDeliveredAt { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason why self-monitoring delivery has not succeeded or failed. This field can be empty during normal delivery.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WaitingForLogSample</para>
                    /// </summary>
                    [NameInMap("reason")]
                    [Validation(Required=false)]
                    public string Reason { get; set; }

                    /// <summary>
                    /// <para>The name of the target store maintained by the platform in the specified customer project. The store is a Logstore for logs and a MetricStore for metrics. The actual value returned prevails.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>managed-collector-logs-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("store")]
                    [Validation(Required=false)]
                    public string Store { get; set; }

                }

                /// <summary>
                /// <para>The name of the target SLS project for customer self-monitoring logs and metrics. When delivery is enabled, use an existing and authorized project under the current account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>collector-telemetry-example</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The region ID of the target SLS project for self-monitoring. This must match the actual region of the specified project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the virtual private cloud (VPC). The VPC must be the same as the VPC to which the vSwitch and security group belong, and the region must be the same as the region of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf6abcdefghijklmnopqr</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The name of the workspace. The workspace must exist in the current account and the requested region. To use the default workspace, set this parameter to default.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The actual page size used. If omitted or set to 0, the default value 20 is used. The maximum value is 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Do not specify this parameter in the first request. For subsequent requests, use the nextToken value returned from the previous response. Make sure that the account, region, workspace, and filter conditions remain the same. An empty response indicates that no more pages exist. The example only demonstrates the encoding format. Do not manually construct the token for actual requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDptYy0wMTIzNDU2Nzg5YWJjZGVmMDEyMzQ1Njc4OWFiY2RlZg</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. This ID is used to locate server-side requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
