// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateLogtailPipelineConfigRequest : TeaModel {
        /// <summary>
        /// <para>The list of aggregator plugins.</para>
        /// <remarks>
        /// <para>Notice: Valid only when extended processing plugins are used. A maximum of one aggregator plugin is allowed.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///     {
        ///       &quot;type&quot;: &quot;aggregator_context&quot;
        ///     }
        /// ]</para>
        /// </summary>
        [NameInMap("aggregators")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Aggregators { get; set; }

        /// <summary>
        /// <para>The name of the configuration.</para>
        /// <remarks>
        /// <para>Notice: Must be consistent with the outer configName parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-config</para>
        /// </summary>
        [NameInMap("configName")]
        [Validation(Required=false)]
        public string ConfigName { get; set; }

        /// <summary>
        /// <para>The list of output plugins.</para>
        /// <remarks>
        /// <para>Notice: Currently, only one Simple Log Service output plugin is allowed.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("flushers")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Flushers { get; set; }

        /// <summary>
        /// <para>The global configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;topicType&quot;: &quot;filepath&quot;,
        ///     &quot;topicFormat&quot;: &quot;/var/log/(.*).log&quot;,
        ///     &quot;enableTimestampNanosecond&quot;: false
        ///   }</para>
        /// </summary>
        [NameInMap("global")]
        [Validation(Required=false)]
        public Dictionary<string, object> Global { get; set; }

        /// <summary>
        /// <para>The list of input plugins.</para>
        /// <remarks>
        /// <para>Notice: Currently, only one input plugin can be configured.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("inputs")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Inputs { get; set; }

        /// <summary>
        /// <para>The log sample. Multiple logs are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-06-14 11:13:29.796 | DEBUG    | <b>main</b>:<module>:1 - hello world</para>
        /// </summary>
        [NameInMap("logSample")]
        [Validation(Required=false)]
        public string LogSample { get; set; }

        /// <summary>
        /// <para>The list of processing plugins.</para>
        /// <remarks>
        /// <para>Processing plugins are divided into native processing plugins and extended processing plugins. For more information, refer to <a href="https://help.aliyun.com/document_detail/64957.html">Processing plugins</a>.</para>
        /// </remarks>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Native plugins can only be used to collect text logs.</description></item>
        /// <item><description>Adding native plugins and extended plugins at the same time is not supported.</description></item>
        /// <item><description>When using native plugins, the following requirements must be met:<list type="bullet">
        /// <item><description>The first processing plugin must be a regex parsing plugin, delimiter mode parsing plugin, JSON parsing plugin, NGINX mode parsing plugin, Apache mode parsing plugin, or IIS mode parsing plugin.</description></item>
        /// <item><description>Only one time parsing plugin, one filtering plugin, and multiple desensitization plugins are allowed after the first processing plugin.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// </summary>
        [NameInMap("processors")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Processors { get; set; }

        /// <summary>
        /// <para>The task configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;taskId&quot;:&quot;xxxxxxxxx&quot;}</para>
        /// </summary>
        [NameInMap("task")]
        [Validation(Required=false)]
        public Dictionary<string, object> Task { get; set; }

    }

}
