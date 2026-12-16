// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeVulAiAssessmentResultsRequest : TeaModel {
        /// <summary>
        /// <para>The list of vulnerability names.</para>
        /// </summary>
        [NameInMap("RuleNameList")]
        [Validation(Required=false)]
        public List<string> RuleNameList { get; set; }

        /// <summary>
        /// <para>The list of vulnerability types.</para>
        /// </summary>
        [NameInMap("TypeList")]
        [Validation(Required=false)]
        public List<string> TypeList { get; set; }

    }

}
