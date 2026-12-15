// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class LogtailPipelineConfig : TeaModel {
        /// <summary>
        /// <para>The aggregation plugins.</para>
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
        /// <para>The configuration name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-config</para>
        /// </summary>
        [NameInMap("configName")]
        [Validation(Required=false)]
        public string ConfigName { get; set; }

        /// <summary>
        /// <para>The creation time, which is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1655176807</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public long? CreateTime { get; set; }

        /// <summary>
        /// <para>The output plugins.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("flushers")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Flushers { get; set; }

        /// <summary>
        /// <para>The global information.</para>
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
        /// <para>The input plugins.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("inputs")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Inputs { get; set; }

        /// <summary>
        /// <para>The last modification time, which is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1655176807</para>
        /// </summary>
        [NameInMap("lastModifyTime")]
        [Validation(Required=false)]
        public long? LastModifyTime { get; set; }

        /// <summary>
        /// <para>The log sample.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1 - - [10/Jun/2022:12:36:49 +0800] &quot;GET /index.html HTTP/1.1&quot; 200</para>
        /// </summary>
        [NameInMap("logSample")]
        [Validation(Required=false)]
        public string LogSample { get; set; }

        /// <summary>
        /// <para>The processor plugins.</para>
        /// </summary>
        [NameInMap("processors")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Processors { get; set; }

        /// <summary>
        /// <para>The task configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Type&quot;: &quot;task_example&quot;}</para>
        /// </summary>
        [NameInMap("task")]
        [Validation(Required=false)]
        public Dictionary<string, object> Task { get; set; }

    }

}
