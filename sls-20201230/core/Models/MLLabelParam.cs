// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class MLLabelParam : TeaModel {
        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1695090077</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public long? CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the tag table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Default table</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The unique identifier of the tag table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abbd488f6dd42d294495fb780858e83d</para>
        /// </summary>
        [NameInMap("labelId")]
        [Validation(Required=false)]
        public string LabelId { get; set; }

        /// <summary>
        /// <para>The last modification time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1695090077</para>
        /// </summary>
        [NameInMap("lastModifyTime")]
        [Validation(Required=false)]
        public long? LastModifyTime { get; set; }

        /// <summary>
        /// <para>The name of the tag table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tag table</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The settings of the tag table.</para>
        /// </summary>
        [NameInMap("settings")]
        [Validation(Required=false)]
        public List<MLLabelParamSettings> Settings { get; set; }
        public class MLLabelParamSettings : TeaModel {
            /// <summary>
            /// <para>The configuration details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;&quot;</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The configuration mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>builtin</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The task type of the configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Trace.RCA</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The version number of the configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.01</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>The type of the tag table. Valid values: Log, Metric, Trace, and LLM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Log</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
