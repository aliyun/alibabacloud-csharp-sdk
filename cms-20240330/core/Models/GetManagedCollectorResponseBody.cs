// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetManagedCollectorResponseBody : TeaModel {
        /// <summary>
        /// <para>The running status, effective configuration, and private network access information of the specified instance.</para>
        /// </summary>
        [NameInMap("collector")]
        [Validation(Required=false)]
        public GetManagedCollectorResponseBodyCollector Collector { get; set; }
        public class GetManagedCollectorResponseBodyCollector : TeaModel {
            /// <summary>
            /// <para>Indicates whether the current effective configuration references and enables the platform ARMS trace exporter. A value of true indicates that the exporter is enabled. A value of false indicates that the exporter is disabled. This value does not indicate that the target workspace has successfully received and stored the data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("armsExportEnabled")]
            [Validation(Required=false)]
            public bool? ArmsExportEnabled { get; set; }

            /// <summary>
            /// <para>The instance identity of the managed collector. This value is returned by the create operation. Use the same instance identity for query, update, and delete operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc-0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("collectorId")]
            [Validation(Required=false)]
            public string CollectorId { get; set; }

            /// <summary>
            /// <para>The open-source version number of the collector. Valid values are returned by ListManagedCollectorRuntimeVersions in the current region. When switching versions, submit the complete configYaml that matches the target version at the same time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.165.0</para>
            /// </summary>
            [NameInMap("collectorVersion")]
            [Validation(Required=false)]
            public string CollectorVersion { get; set; }

            /// <summary>
            /// <para>The effective native YAML of the customer. This is returned only by GetManagedCollector when includeConfig is set to true and an effective configuration exists. List queries do not return the configuration content.</para>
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
            public GetManagedCollectorResponseBodyCollectorEndpoint Endpoint { get; set; }
            public class GetManagedCollectorResponseBodyCollectorEndpoint : TeaModel {
                /// <summary>
                /// <para>The private OTLP access address of the instance, which can be a private IP address or a domain name. The client uses this return value and the protocol ports in ports to connect. The actual address is subject to the instance return value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.1.10</para>
                /// </summary>
                [NameInMap("host")]
                [Validation(Required=false)]
                public string Host { get; set; }

                /// <summary>
                /// <para>The mapping from enabled OTLP protocols to TCP port numbers. grpc corresponds to 4317, and http corresponds to 4318.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;grpc&quot;:4317,&quot;http&quot;:4318}</para>
                /// </summary>
                [NameInMap("ports")]
                [Validation(Required=false)]
                public Dictionary<string, long?> Ports { get; set; }

                /// <summary>
                /// <para>The server name used by the client to validate the receiver TLS certificate. It is used in conjunction with the private access address.</para>
                /// 
                /// <b>Example:</b>
                /// <para>collector.example.com</para>
                /// </summary>
                [NameInMap("tlsServerName")]
                [Validation(Required=false)]
                public string TlsServerName { get; set; }

            }

            /// <summary>
            /// <para>The accepted revision, processing result, and desensitized reason of the latest runtime configuration change.</para>
            /// </summary>
            [NameInMap("lastChange")]
            [Validation(Required=false)]
            public GetManagedCollectorResponseBodyCollectorLastChange LastChange { get; set; }
            public class GetManagedCollectorResponseBodyCollectorLastChange : TeaModel {
                /// <summary>
                /// <para>The reason for the result or the desensitized diagnostic information. This parameter can be empty if there is no diagnostic reason.</para>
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
                /// <para>The instance revision number, which indicates the instance change revision accepted by the control plane. Pass the current value obtained from the query to expectedVersion during an update.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("revision")]
                [Validation(Required=false)]
                public long? Revision { get; set; }

            }

            /// <summary>
            /// <para>The name of the managed collector instance.</para>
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
            public GetManagedCollectorResponseBodyCollectorNetwork Network { get; set; }
            public class GetManagedCollectorResponseBodyCollectorNetwork : TeaModel {
                /// <summary>
                /// <para>The enabled OTLP receiving protocols. The collection can include grpc and http, which correspond to ports 4317 and 4318 respectively.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;grpc&quot;, &quot;http&quot;]</para>
                /// </summary>
                [NameInMap("protocols")]
                [Validation(Required=false)]
                public List<string> Protocols { get; set; }

                /// <summary>
                /// <para>The resource specifications for running the collector. Currently, standard is supported. If omitted, the platform standard specifications are used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>standard</para>
                /// </summary>
                [NameInMap("resourceProfile")]
                [Validation(Required=false)]
                public string ResourceProfile { get; set; }

                /// <summary>
                /// <para>The ID of the security group in the customer VPC. The security group must belong to the specified VPC and have corresponding network rules configured based on the receiving protocols and access sources.</para>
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
                /// <para>The ID of the vSwitch in the customer VPC, which is used to allocate the ENI address for accessing the customer network. The vSwitch must belong to the specified VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("vSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <para>The ID of the customer VPC. The VPC must be the same as the vSwitch and security group, and the region must be the same as the instance region.</para>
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
            /// <para>The instance revision number, which indicates the instance change revision accepted by the control plane. Pass the current value obtained from the query to expectedVersion during an update.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>The instance status. Valid values: Creating, Running, Updating, Failed, Deleting, and Deleted. The status after an operation is accepted does not indicate that the asynchronous deployment or cleanup is complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The configuration or result of delivering collector self-monitoring logs and metrics to the customer Simple Log Service project.</para>
            /// </summary>
            [NameInMap("telemetry")]
            [Validation(Required=false)]
            public GetManagedCollectorResponseBodyCollectorTelemetry Telemetry { get; set; }
            public class GetManagedCollectorResponseBodyCollectorTelemetry : TeaModel {
                /// <summary>
                /// <para>Specifies whether to deliver collector self-monitoring logs and metrics to the specified customer Simple Log Service project. A value of true indicates that the delivery is enabled. A value of false indicates that the delivery is disabled.</para>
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
                public GetManagedCollectorResponseBodyCollectorTelemetryLogs Logs { get; set; }
                public class GetManagedCollectorResponseBodyCollectorTelemetryLogs : TeaModel {
                    /// <summary>
                    /// <para>The self-monitoring delivery status. Valid values: Disabled, Pending, Active, and Failed. The latest successful delivery time is separately indicated by lastDeliveredAt.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Active</para>
                    /// </summary>
                    [NameInMap("deliveryStatus")]
                    [Validation(Required=false)]
                    public string DeliveryStatus { get; set; }

                    /// <summary>
                    /// <para>The time when data was last successfully delivered, in UTC ISO 8601 format, such as 2026-12-10T02:00:00Z. This parameter can be empty if no successful delivery has been observed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-10T02:00:00Z</para>
                    /// </summary>
                    [NameInMap("lastDeliveredAt")]
                    [Validation(Required=false)]
                    public string LastDeliveredAt { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason why the self-monitoring delivery has not succeeded or failed. This parameter can be empty during normal delivery.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WaitingForLogSample</para>
                    /// </summary>
                    [NameInMap("reason")]
                    [Validation(Required=false)]
                    public string Reason { get; set; }

                    /// <summary>
                    /// <para>The name of the target storage maintained by the platform in the specified customer project. The storage is a Logstore for logs and a Metricstore for metrics. The actual return value prevails.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>managed-collector-logs-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("store")]
                    [Validation(Required=false)]
                    public string Store { get; set; }

                }

                /// <summary>
                /// <para>The target storage, status, success time, and diagnostic reason for self-monitoring metrics delivery.</para>
                /// </summary>
                [NameInMap("metrics")]
                [Validation(Required=false)]
                public GetManagedCollectorResponseBodyCollectorTelemetryMetrics Metrics { get; set; }
                public class GetManagedCollectorResponseBodyCollectorTelemetryMetrics : TeaModel {
                    /// <summary>
                    /// <para>The self-monitoring delivery status. Valid values: Disabled, Pending, Active, and Failed. The latest successful delivery time is separately indicated by lastDeliveredAt.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Active</para>
                    /// </summary>
                    [NameInMap("deliveryStatus")]
                    [Validation(Required=false)]
                    public string DeliveryStatus { get; set; }

                    /// <summary>
                    /// <para>The time when data was last successfully delivered, in UTC ISO 8601 format, such as 2026-12-10T02:00:00Z. This parameter can be empty if no successful delivery has been observed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-10T02:00:00Z</para>
                    /// </summary>
                    [NameInMap("lastDeliveredAt")]
                    [Validation(Required=false)]
                    public string LastDeliveredAt { get; set; }

                    /// <summary>
                    /// <para>The desensitized reason why the self-monitoring delivery has not succeeded or failed. This parameter can be empty during normal delivery.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>WaitingForLogSample</para>
                    /// </summary>
                    [NameInMap("reason")]
                    [Validation(Required=false)]
                    public string Reason { get; set; }

                    /// <summary>
                    /// <para>The name of the target storage maintained by the platform in the specified customer project. The storage is a Logstore for logs and a Metricstore for metrics. The actual return value prevails.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>managed-collector-logs-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("store")]
                    [Validation(Required=false)]
                    public string Store { get; set; }

                }

                /// <summary>
                /// <para>The name of the target Simple Log Service project for customer self-monitoring logs and metrics. When delivery is enabled, use an existing and authorized project under the current account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>collector-telemetry-example</para>
                /// </summary>
                [NameInMap("project")]
                [Validation(Required=false)]
                public string Project { get; set; }

                /// <summary>
                /// <para>The region ID of the target Simple Log Service project for self-monitoring. The region ID must be the same as the actual region of the specified project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("regionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the customer VPC. The VPC must be the same as the vSwitch and security group, and the region must be the same as the instance region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf6abcdefghijklmnopqr</para>
            /// </summary>
            [NameInMap("vpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>The name of the workspace. The workspace must exist in the current account and the requested region. Set this parameter to default to use the default workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate server-side requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
