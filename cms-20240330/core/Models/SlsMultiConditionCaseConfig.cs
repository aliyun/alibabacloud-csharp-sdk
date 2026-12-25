// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SlsMultiConditionCaseConfig : TeaModel {
        [NameInMap("condition")]
        [Validation(Required=false)]
        public string Condition { get; set; }

        [NameInMap("countCondition")]
        [Validation(Required=false)]
        public string CountCondition { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("countOperator")]
        [Validation(Required=false)]
        [Obsolete]
        public string CountOperator { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("countThreshold")]
        [Validation(Required=false)]
        [Obsolete]
        public long? CountThreshold { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("matchField")]
        [Validation(Required=false)]
        [Obsolete]
        public string MatchField { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("matchOperator")]
        [Validation(Required=false)]
        [Obsolete]
        public string MatchOperator { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("matchValue")]
        [Validation(Required=false)]
        [Obsolete]
        public string MatchValue { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>HAS_DATA</para>
        /// </summary>
        [NameInMap("operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <term><b>Obsolete</b></term>
        [NameInMap("rawCondition")]
        [Validation(Required=false)]
        [Obsolete]
        public string RawCondition { get; set; }

        [NameInMap("severity")]
        [Validation(Required=false)]
        public string Severity { get; set; }

    }

}
