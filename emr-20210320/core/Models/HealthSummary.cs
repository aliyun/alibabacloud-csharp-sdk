// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class HealthSummary : TeaModel {
        /// <summary>
        /// <para>The bad count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("BadCount")]
        [Validation(Required=false)]
        public long? BadCount { get; set; }

        /// <summary>
        /// <para>The good count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("GoodCount")]
        [Validation(Required=false)]
        public long? GoodCount { get; set; }

        /// <summary>
        /// <para>The none count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("NoneCount")]
        [Validation(Required=false)]
        public long? NoneCount { get; set; }

        /// <summary>
        /// <para>The stopped count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("StoppedCount")]
        [Validation(Required=false)]
        public long? StoppedCount { get; set; }

        /// <summary>
        /// <para>The total count of component instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// <para>The unknown count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("UnknownCount")]
        [Validation(Required=false)]
        public long? UnknownCount { get; set; }

        /// <summary>
        /// <para>The warning count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("WarningCount")]
        [Validation(Required=false)]
        public long? WarningCount { get; set; }

    }

}
