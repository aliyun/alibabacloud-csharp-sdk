// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyImageFixCycleConfigRequest : TeaModel {
        /// <summary>
        /// <para>The scheduled fix cycle. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("ImageFixCycle")]
        [Validation(Required=false)]
        public int? ImageFixCycle { get; set; }

        /// <summary>
        /// <para>The scheduled image fix switch.</para>
        /// <list type="bullet">
        /// <item><description><b>on</b>: Enabled.</description></item>
        /// <item><description><b>off</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>on</para>
        /// </summary>
        [NameInMap("ImageFixSwitch")]
        [Validation(Required=false)]
        public string ImageFixSwitch { get; set; }

        /// <summary>
        /// <para>The scope of scheduled image fixes. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>type</b>: The target type. Fixed value: repo.</description></item>
        /// <item><description><b>target</b>: The target content. Format: namespace/image repository.</description></item>
        /// </list>
        /// <para>This parameter is required when ImageFixSwitch is set to on. If this parameter is not provided, the service returns HTTP 400, error code -101, and the error message &quot;illegal parameter, param is fixTarget&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;repo&quot;,&quot;target&quot;:[&quot;cdp-uat/zentao&quot;,&quot;qa-dac/yyuan9&quot;,&quot;cafdms-qa/xxl-job-admin&quot;]}</para>
        /// </summary>
        [NameInMap("ImageFixTarget")]
        [Validation(Required=false)]
        public string ImageFixTarget { get; set; }

        /// <summary>
        /// <para>The time range during which the image was modified. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("ImageTimeRange")]
        [Validation(Required=false)]
        public int? ImageTimeRange { get; set; }

        /// <summary>
        /// <para>The ID of the resource folder member account (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
