// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class Script : TeaModel {
        /// <summary>
        /// <para>The execution failure policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FAILED_CONTINUE: Does not block cluster creation or cluster scaling upon failure.</description></item>
        /// <item><description>FAILED_BLOCK: Blocks cluster creation or cluster scaling upon failure.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FAILED_CONTINUE</para>
        /// </summary>
        [NameInMap("ExecutionFailStrategy")]
        [Validation(Required=false)]
        public string ExecutionFailStrategy { get; set; }

        /// <summary>
        /// <para>The execution timing of the script. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>BEFORE_INSTALL: Before the application is installed.</description></item>
        /// <item><description>BEFORE_START: Before the application is started.</description></item>
        /// <item><description>AFTER_STARTED: After the application is started.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>BEFORE_INSTALL</para>
        /// </summary>
        [NameInMap("ExecutionMoment")]
        [Validation(Required=false)]
        public string ExecutionMoment { get; set; }

        /// <summary>
        /// <para>The node selector.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("NodeSelector")]
        [Validation(Required=false)]
        public NodeSelector NodeSelector { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <remarks>
        /// <para><b>[Deprecated]</b> Scripts are executed in the order in which they are defined.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        [Obsolete]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The execution parameters of the script. Optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-host 10.0.10.5 -m 30</para>
        /// </summary>
        [NameInMap("ScriptArgs")]
        [Validation(Required=false)]
        public string ScriptArgs { get; set; }

        /// <summary>
        /// <para>The name of the script. Required. The name must be 1 to 64 characters in length and must start with a letter or a Chinese character. It cannot start with http:// or https://. It can contain Chinese characters, English letters, digits, underscores (_), and hyphens (-).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ScriptName-1</para>
        /// </summary>
        [NameInMap("ScriptName")]
        [Validation(Required=false)]
        public string ScriptName { get; set; }

        /// <summary>
        /// <para>The OSS path of the script. Required. Must start with oss://.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://bucket1/update_hosts.sh</para>
        /// </summary>
        [NameInMap("ScriptPath")]
        [Validation(Required=false)]
        public string ScriptPath { get; set; }

    }

}
