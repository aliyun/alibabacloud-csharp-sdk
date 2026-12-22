// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ValueConstraints : TeaModel {
        /// <summary>
        /// <para>The default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DefaultValue")]
        [Validation(Required=false)]
        public int? DefaultValue { get; set; }

        /// <summary>
        /// <para>The end value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5000</para>
        /// </summary>
        [NameInMap("End")]
        [Validation(Required=false)]
        public int? End { get; set; }

        /// <summary>
        /// <para>The start value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Start")]
        [Validation(Required=false)]
        public int? Start { get; set; }

        /// <summary>
        /// <para>The step size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Step")]
        [Validation(Required=false)]
        public int? Step { get; set; }

        /// <summary>
        /// <para>The value constraint type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STEP</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The enumeration values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[1]</para>
        /// </summary>
        [NameInMap("Values")]
        [Validation(Required=false)]
        public List<int?> Values { get; set; }

    }

}
