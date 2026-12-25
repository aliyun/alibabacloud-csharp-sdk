// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteAutoTagRulesRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The rule IDs. Separate multiple IDs with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListAutoTagRules~~">ListAutoTagRules</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2331,56,5644</para>
        /// </summary>
        [NameInMap("RuleIdList")]
        [Validation(Required=false)]
        public string RuleIdList { get; set; }

    }

}
