// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateManagedCollectorRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token. It is required for create and update requests that are not dry runs. The length is 1 to 64 printable ASCII characters. Use the original value when retrying the same request, and use a new value for different configuration changes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector-create-20261210-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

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
        /// <para>The complete native YAML string used by this version of the Collector. The UTF-8 encoded size must not exceed 256 KiB. The OTLP receiver protocols must be consistent with the selected protocols. The trace pipeline can reference the platform-injected otlp_grpc or arms exporter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>receivers:\n  otlp:\n    protocols:\n      grpc: {}\n      http: {}\nprocessors:\n  batch: {}\nservice:\n  pipelines:\n    traces:\n      receivers: [otlp]\n      processors: [batch]\n      exporters: [otlp_grpc/arms]\n</para>
        /// </summary>
        [NameInMap("configYaml")]
        [Validation(Required=false)]
        public string ConfigYaml { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a control plane dry run only. A value of true returns only the dry run results without creating or updating the instance. A value of false accepts the actual changes. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The instance revision number for concurrency validation. Call GetManagedCollector to obtain the collector.revision value and pass it as is. If the revision does not match, the current update is not accepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("expectedVersion")]
        [Validation(Required=false)]
        public long? ExpectedVersion { get; set; }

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
        /// <para>Specifies whether to restore the previous running configuration. If set to true, do not submit it together with new values for collectorVersion, configYaml, protocols, or tlsSecretRef. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("restorePrevious")]
        [Validation(Required=false)]
        public bool? RestorePrevious { get; set; }

        /// <summary>
        /// <para>The configurations or results of delivering Collector self-monitoring logs and metrics to the customer&quot;s Simple Log Service (SLS) project.</para>
        /// </summary>
        [NameInMap("telemetry")]
        [Validation(Required=false)]
        public UpdateManagedCollectorRequestTelemetry Telemetry { get; set; }
        public class UpdateManagedCollectorRequestTelemetry : TeaModel {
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
            /// <para>The region ID of the destination SLS project for self-monitoring. It must be consistent with the actual region of the specified project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>The reference name of the authorized mutual TLS credentials for the OTLP receiver. Use a reference that can be resolved by the platform. Do not submit the certificate or private key content in this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector-tls</para>
        /// </summary>
        [NameInMap("tlsSecretRef")]
        [Validation(Required=false)]
        public string TlsSecretRef { get; set; }

    }

}
