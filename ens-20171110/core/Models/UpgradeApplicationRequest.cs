// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class UpgradeApplicationRequest : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a2bac6f4-75dc-455e-8389-2dc8e47526d3</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        /// <summary>
        /// <para>The canary upgrade information template, which is a JSON-formatted string. The content includes:</para>
        /// <list type="bullet">
        /// <item><description>Version range to be upgraded</description></item>
        /// <item><description>Target version configuration</description></item>
        /// <item><description>Resource canary release selection strategy</description></item>
        /// <item><description>Intelligent upgrade strategy (such as time windows and utilization thresholds)</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;fromAppVersions&quot;:{        &quot;operator&quot;:&quot;In&quot;,        &quot;values&quot;:[            &quot;v1&quot;,            &quot;v2&quot;        ]    },    &quot;toAppVersion&quot;:&quot;v3&quot;,    &quot;descrip&quot;:&quot;xxx&quot;,    &quot;workload&quot;:[        {            &quot;name&quot;:&quot;nginx&quot;,            &quot;podSpec&quot;:{            }        }    ],    &quot;upgradeStrategy&quot;:{        &quot;name&quot;:&quot;ScheduleToISP&quot;,        &quot;parameters&quot;:{            &quot;operator&quot;:&quot;In&quot;,            &quot;values&quot;:[                &quot;telecom&quot;            ]        }    },    &quot;autoUpgradeStrategy&quot;:{        &quot;name&quot;:&quot;AdjustToPodUsage&quot;,        &quot;checkInterval&quot;:600,        &quot;startTime&quot;:&quot;2021-02-19 00:00:00&quot;,        &quot;startHourPoint&quot;:&quot;0&quot;,        &quot;endHourPoint&quot;:&quot;8&quot;,        &quot;endTime&quot;:&quot;2021-02-19 08:00:00&quot;,        &quot;level&quot;:&quot;RegionId&quot;,        &quot;rules&quot;:[            {                &quot;regionCodes&quot;:[                    &quot;cn-wuxi-telecom_unicom_cmcc&quot;,                    &quot;cn-shijiazhuang-telecom_unicom_cmcc&quot;                ],                &quot;usageRatioLimit&quot;:{                    &quot;maxPodUsageRatio&quot;:50                },                &quot;maxUpgradingRatio&quot;:50            },            {                &quot;regionCodes&quot;:[                    &quot;cn-wuhan-telecom_unicom_cmcc&quot;                ],                &quot;usageRatioLimit&quot;:{                    &quot;maxPodUsageRatio&quot;:30                },                &quot;maxUpgradingRatio&quot;:20            },            {                &quot;regionCodes&quot;:[                    &quot;All&quot;                ],                &quot;usageRatioLimit&quot;:{                    &quot;maxPodUsageRatio&quot;:20                },                &quot;maxUpgradingRatio&quot;:50,                &quot;maxUpgradingCount&quot;:2            }        ]    }}</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public string Template { get; set; }

        /// <summary>
        /// <para>The timeout period for the asynchronous upgrade of the application, in seconds. Default value: 300.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800</para>
        /// </summary>
        [NameInMap("Timeout")]
        [Validation(Required=false)]
        public int? Timeout { get; set; }

    }

}
