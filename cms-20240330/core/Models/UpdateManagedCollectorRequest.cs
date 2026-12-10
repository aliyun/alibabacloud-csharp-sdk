// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateManagedCollectorRequest : TeaModel {
        /// <summary>
        /// <para>幂等令牌，非预检的创建和修改请求须提供。长度为 1 至 64 个可见 ASCII 字符；同一请求重试时沿用原值，不同配置变更使用新值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector-create-20261210-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Collector 开源版本号。可选值由当前地域的 ListManagedCollectorRuntimeVersions 返回；切换版本时同时提交与目标版本匹配的完整 configYaml。</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.165.0</para>
        /// </summary>
        [NameInMap("collectorVersion")]
        [Validation(Required=false)]
        public string CollectorVersion { get; set; }

        /// <summary>
        /// <para>该版本 Collector 使用的完整原生 YAML 字符串，UTF-8 编码不超过 256 KiB。OTLP receiver 协议须与选定的 protocols 一致；Trace pipeline 可引用平台注入的 otlp_grpc/arms exporter。</para>
        /// 
        /// <b>Example:</b>
        /// <para>receivers:\n  otlp:\n    protocols:\n      grpc: {}\n      http: {}\nprocessors:\n  batch: {}\nservice:\n  pipelines:\n    traces:\n      receivers: [otlp]\n      processors: [batch]\n      exporters: [otlp_grpc/arms]\n</para>
        /// </summary>
        [NameInMap("configYaml")]
        [Validation(Required=false)]
        public string ConfigYaml { get; set; }

        /// <summary>
        /// <para>是否仅执行管控预检。true 只返回预检结果，不创建或更新实例；false 受理实际变更，默认 false。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>并发校验的实例修订号。先调用 GetManagedCollector 取得 collector.revision，再将该值原样传入；修订不匹配时本次修改不会受理。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("expectedVersion")]
        [Validation(Required=false)]
        public long? ExpectedVersion { get; set; }

        /// <summary>
        /// <para>已开启的 OTLP 接收协议集合，可包含 grpc 和 http，分别对应 4317、4318 端口。</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;grpc&quot;, &quot;http&quot;]</para>
        /// </summary>
        [NameInMap("protocols")]
        [Validation(Required=false)]
        public List<string> Protocols { get; set; }

        /// <summary>
        /// <para>是否恢复上一版运行配置。true 时不与 collectorVersion、configYaml、protocols 或 tlsSecretRef 的新值同时提交；默认 false。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("restorePrevious")]
        [Validation(Required=false)]
        public bool? RestorePrevious { get; set; }

        /// <summary>
        /// <para>Collector 自监控日志和指标向客户 SLS Project 投递的配置或结果。</para>
        /// </summary>
        [NameInMap("telemetry")]
        [Validation(Required=false)]
        public UpdateManagedCollectorRequestTelemetry Telemetry { get; set; }
        public class UpdateManagedCollectorRequestTelemetry : TeaModel {
            /// <summary>
            /// <para>是否向指定客户 SLS Project 投递 Collector 自监控日志和指标。true 表示开启，false 表示关闭。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>客户自监控日志和指标的目标 SLS Project 名称。开启投递时使用当前账号下已存在、已授权的 Project。</para>
            /// 
            /// <b>Example:</b>
            /// <para>collector-telemetry-example</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>自监控目标 SLS Project 所在的地域 ID；应与指定 Project 的实际地域一致。</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

        }

        /// <summary>
        /// <para>已授权的 OTLP 接收端双向 TLS 凭证引用名称。使用平台可解析的引用，不在本参数中提交证书或私钥正文。</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector-tls</para>
        /// </summary>
        [NameInMap("tlsSecretRef")]
        [Validation(Required=false)]
        public string TlsSecretRef { get; set; }

    }

}
