// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateManagedCollectorRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token. It is required for create and update requests that are not dry runs. The length must be 1 to 64 visible ASCII characters. Use the original value when retrying the same request, and use a new value for different configuration changes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector-create-20261210-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a control plane dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Returns only the dry run result without creating or updating the instance.</description></item>
        /// <item><description>false: Processes the actual changes.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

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
        /// <para>The initial runtime version, complete native YAML, and customer network configuration of the instance.</para>
        /// </summary>
        [NameInMap("spec")]
        [Validation(Required=false)]
        public CreateManagedCollectorRequestSpec Spec { get; set; }
        public class CreateManagedCollectorRequestSpec : TeaModel {
            /// <summary>
            /// <para>The open-source version number of the Collector. Valid values are returned by ListManagedCollectorRuntimeVersions in the current region. When switching versions, submit the complete configYaml that matches the target version at the same time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.165.0</para>
            /// </summary>
            [NameInMap("collectorVersion")]
            [Validation(Required=false)]
            public string CollectorVersion { get; set; }

            /// <summary>
            /// <para>The complete native YAML string used by this version of the Collector. The UTF-8 encoded size must not exceed 256 KiB. The OTLP receiver protocol must match the selected protocols. The trace pipeline can reference the platform-injected otlp_grpc or arms exporter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>receivers:\n  otlp:\n    protocols:\n      grpc: {}\n      http: {}\nprocessors:\n  batch: {}\nservice:\n  pipelines:\n    traces:\n      receivers: [otlp]\n      processors: [batch]\n      exporters: [otlp_grpc/arms]\n</para>
            /// </summary>
            [NameInMap("configYaml")]
            [Validation(Required=false)]
            public string ConfigYaml { get; set; }

            /// <summary>
            /// <para>The customer VPC, vSwitch, security group, OTLP receiving protocols, and TLS credential references used by the instance.</para>
            /// </summary>
            [NameInMap("network")]
            [Validation(Required=false)]
            public CreateManagedCollectorRequestSpecNetwork Network { get; set; }
            public class CreateManagedCollectorRequestSpecNetwork : TeaModel {
                /// <summary>
                /// <para>The set of enabled OTLP receiving protocols. It can include grpc and http, which correspond to ports 4317 and 4318, respectively.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;grpc&quot;, &quot;http&quot;]</para>
                /// </summary>
                [NameInMap("protocols")]
                [Validation(Required=false)]
                public List<string> Protocols { get; set; }

                /// <summary>
                /// <para>The resource specifications for running the Collector. Currently, standard is supported. If omitted, the platform standard specifications are used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>standard</para>
                /// </summary>
                [NameInMap("resourceProfile")]
                [Validation(Required=false)]
                public string ResourceProfile { get; set; }

                /// <summary>
                /// <para>The ID of the security group in the customer VPC. It must belong to the specified vpcId, and the corresponding network rules must be configured based on the receiving protocols and access sources.</para>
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
                /// <para>The ID of the vSwitch in the customer VPC, which is used to allocate the elastic network interface (ENI) address for accessing the customer network. It must belong to the specified vpcId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("vSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <para>The ID of the customer VPC. It must belong to the same VPC as the vSwitch and security group, and the region must match the instance region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-uf6abcdefghijklmnopqr</para>
                /// </summary>
                [NameInMap("vpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

            }

        }

        /// <summary>
        /// <para>The configuration or result of delivering Collector self-monitoring logs and metrics to the customer Simple Log Service (SLS) project.</para>
        /// </summary>
        [NameInMap("telemetry")]
        [Validation(Required=false)]
        public CreateManagedCollectorRequestTelemetry Telemetry { get; set; }
        public class CreateManagedCollectorRequestTelemetry : TeaModel {
            /// <summary>
            /// <para>Specifies whether to deliver Collector self-monitoring logs and metrics to the specified customer SLS project. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The name of the destination SLS project for customer self-monitoring logs and metrics. When delivery is enabled, use an existing and authorized project under the current account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>collector-telemetry-example</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The region ID of the destination SLS project for self-monitoring. It must match the actual region of the specified project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

    }

}
