// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class GetArchiveRuleRequest : TeaModel {
        /// <summary>
        /// <para>The name of the analyzer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>analyzer-example</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The name of the archive rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule-example</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

    }

}
