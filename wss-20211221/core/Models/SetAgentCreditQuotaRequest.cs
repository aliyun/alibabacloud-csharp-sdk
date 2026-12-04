// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wss20211221.Models
{
    public class SetAgentCreditQuotaRequest : TeaModel {
        /// <summary>
        /// <para>The list of agent IDs.</para>
        /// </summary>
        [NameInMap("AgentIds")]
        [Validation(Required=false)]
        public List<string> AgentIds { get; set; }

        /// <summary>
        /// <para>The agent type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>JVSClaw</para>
        /// </summary>
        [NameInMap("AgentType")]
        [Validation(Required=false)]
        public string AgentType { get; set; }

        /// <summary>
        /// <para>The business type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BUSINESS</para>
        /// </summary>
        [NameInMap("BizType")]
        [Validation(Required=false)]
        public string BizType { get; set; }

        /// <summary>
        /// <para>The credit quota.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("CreditQuota")]
        [Validation(Required=false)]
        public int? CreditQuota { get; set; }

        /// <summary>
        /// <para>The type of operator scenarios. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NaturalMonthlyOwn or not specified: natural monthly exclusive</description></item>
        /// <item><description>JzYearlyShare: Jz yearly shared</description></item>
        /// <item><description>JzYearlyOwn: Jz yearly exclusive</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NaturalMonthlyOwn</para>
        /// </summary>
        [NameInMap("SceneType")]
        [Validation(Required=false)]
        public string SceneType { get; set; }

    }

}
