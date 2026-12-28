// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ImportAlertRulesRequest : TeaModel {
        /// <summary>
        /// <para>The text of the alert rules to be imported. When format is set to json, pass the JSON array text of rules in the CloudMonitor 2.0 export format. When format is set to prometheusYaml, pass the PrometheusRule YAML text to import the alert rules within it.</para>
        /// 
        /// <b>Example:</b>
        /// <para>metadata:
        ///   name: test-rule-set
        /// spec:
        ///   groups:
        ///     - name: node-alerts
        ///       interval: 2m
        ///       rules:
        ///         - alert: HighCpuUsage
        ///           expr: node_cpu_usage &gt; 90
        ///           for: 5m
        ///           labels:
        ///             severity: critical</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The format of the import rules text. json indicates a CloudMonitor 2.0 rule JSON array, and prometheusYaml indicates PrometheusRule YAML. Default value: json.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prometheusYaml</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public string Format { get; set; }

        /// <summary>
        /// <para>The processing method for alert rules with the same name in the destination workspace. The default value append creates new rules and allows duplicate names. When sync is used, a new rule is created if no rule with the same name exists. If only one rule with the same name exists, it is overwritten and the original notification configuration is retained. If multiple rules with the same name exist, the import is skipped and a prompt is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>append</para>
        /// </summary>
        [NameInMap("importMode")]
        [Validation(Required=false)]
        public string ImportMode { get; set; }

        /// <summary>
        /// <para>The common configuration JSON text used only when format is set to prometheusYaml. All imported rules share this configuration. datasource specifies the Prometheus data source, where type is PROMETHEUS_DS and instanceId is the instance ID. bizSource specifies the business source of the rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;datasource&quot;:{&quot;type&quot;:&quot;PROMETHEUS_DS&quot;,&quot;instanceId&quot;:&quot;prom-demo&quot;,&quot;regionId&quot;:&quot;cn-hangzhou&quot;},&quot;bizSource&quot;:&quot;managed_service_for_prometheus&quot;}</para>
        /// </summary>
        [NameInMap("ruleConfig")]
        [Validation(Required=false)]
        public string RuleConfig { get; set; }

        /// <summary>
        /// <para>The identifier of the destination workspace. If omitted, the default workspace of the current account in the requested region is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
