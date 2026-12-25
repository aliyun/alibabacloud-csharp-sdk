// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AutoPassPolicy : TeaModel {
        /// <summary>
        /// <para>选中的命令前缀，数组必须且只能包含一个前缀；与 fullCommand 二选一。</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;starops sls&quot;]</para>
        /// </summary>
        [NameInMap("commandPrefix")]
        [Validation(Required=false)]
        public List<string> CommandPrefix { get; set; }

        /// <summary>
        /// <para>精确匹配的完整命令，必须为非空命令；与 commandPrefix 二选一。</para>
        /// 
        /// <b>Example:</b>
        /// <para>starops tool list</para>
        /// </summary>
        [NameInMap("fullCommand")]
        [Validation(Required=false)]
        public string FullCommand { get; set; }

        /// <summary>
        /// <para>有效规则必须提供版本，当前为 v1.0.0。</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.0.0</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
