// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeCostRulesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the cost rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-xxx</para>
        /// </summary>
        [NameInMap("CostRuleId")]
        [Validation(Required=false)]
        public string CostRuleId { get; set; }

        /// <summary>
        /// <para>The type of the effective target. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>global</description></item>
        /// <item><description>consumerGroup</description></item>
        /// <item><description>consumer</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>global</para>
        /// </summary>
        [NameInMap("EffectiveTargetType")]
        [Validation(Required=false)]
        public string EffectiveTargetType { get; set; }

        /// <summary>
        /// <para>The value of the effective target.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("EffectiveTargetValue")]
        [Validation(Required=false)]
        public string EffectiveTargetValue { get; set; }

        /// <summary>
        /// <para>The gateway instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-xxxxxxxx</para>
        /// </summary>
        [NameInMap("GwClusterId")]
        [Validation(Required=false)]
        public string GwClusterId { get; set; }

        /// <summary>
        /// <para>The input token tier used for filtering. Rules that include this tier are returned. An empty string specifies the default tier. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0-32K</description></item>
        /// <item><description>32K-64K</description></item>
        /// <item><description>64K-128K</description></item>
        /// <item><description>128K-256K</description></item>
        /// <item><description>256K-512K</description></item>
        /// <item><description>512K-1M</description></item>
        /// <item><description>1M+</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0-32K</para>
        /// </summary>
        [NameInMap("InputTokenTier")]
        [Validation(Required=false)]
        public string InputTokenTier { get; set; }

        /// <summary>
        /// <para>The name of the model, such as gpt-4 or qwen-turbo.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3-max</para>
        /// </summary>
        [NameInMap("ModelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The prefix of the model name. You do not need to add wildcards. The percent sign (%) and underscore (_) are matched as regular characters. If both ModelPrefix and ModelName are specified, the intersection of the two conditions is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3.5-</para>
        /// </summary>
        [NameInMap("ModelPrefix")]
        [Validation(Required=false)]
        public string ModelPrefix { get; set; }

        /// <summary>
        /// <para>The ID of the model service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ms-xxxxxx</para>
        /// </summary>
        [NameInMap("ModelServiceId")]
        [Validation(Required=false)]
        public string ModelServiceId { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>30</b></description></item>
        /// <item><description><b>50</b></description></item>
        /// <item><description><b>100</b></description></item>
        /// </list>
        /// <para>Default value: 30.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
