// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class DescribeConditionIPBInfoRequest : TeaModel {
        /// <summary>
        /// <para>The configuration ID. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>condition_country_config_cn: a mapping list of Chinese country names and their corresponding codes</description></item>
        /// <item><description>condition_country_config_en: a mapping list of English country names and their corresponding codes</description></item>
        /// <item><description>esa_condition_subdivision_1_config_cn: a mapping list of Chinese region (first-level administrative division) names and their corresponding codes</description></item>
        /// <item><description>esa_condition_subdivision_1_config_en: a mapping list of English region (first-level administrative division) names and their corresponding codes</description></item>
        /// <item><description>esa_condition_isp_config_cn: a mapping list of Chinese ISP names and their corresponding codes</description></item>
        /// <item><description>esa_condition_isp_config_en: a mapping list of English ISP names and their corresponding codes</description></item>
        /// <item><description>esa_condition_lb_region_config_cn: a mapping list of Chinese load balancing region names and their corresponding codes</description></item>
        /// <item><description>esa_condition_lb_region_config_en: a mapping list of English load balancing region names and their corresponding codes</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>condition_country_config_cn</para>
        /// </summary>
        [NameInMap("DataId")]
        [Validation(Required=false)]
        public string DataId { get; set; }

    }

}
