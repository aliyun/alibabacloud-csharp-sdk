// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class AckNodeSelector : TeaModel {
        /// <summary>
        /// <para>The list of node labels.</para>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public List<AckNodeSelectorLabels> Labels { get; set; }
        public class AckNodeSelectorLabels : TeaModel {
            /// <summary>
            /// <para>The label key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emr</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The label value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The list of node taints.</para>
        /// </summary>
        [NameInMap("Taints")]
        [Validation(Required=false)]
        public List<AckNodeSelectorTaints> Taints { get; set; }
        public class AckNodeSelectorTaints : TeaModel {
            /// <summary>
            /// <para>The taint effect.</para>
            /// 
            /// <b>Example:</b>
            /// <para>NoSchedule</para>
            /// </summary>
            [NameInMap("Effect")]
            [Validation(Required=false)]
            public string Effect { get; set; }

            /// <summary>
            /// <para>The taint key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emr</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The taint value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
