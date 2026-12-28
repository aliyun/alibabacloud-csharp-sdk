// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribePluginSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the plug-in. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>alinet: AliNet.</para>
        /// </description></item>
        /// <item><description><para>alisecguard: Self-protection.</para>
        /// </description></item>
        /// <item><description><para>alihips: AliHips.</para>
        /// </description></item>
        /// <item><description><para>alidetect: AliDetect.</para>
        /// </description></item>
        /// <item><description><para>yundunmonitor: YundunMonitor.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required. If it is not provided, the API returns HTTP 400 and the error code -101.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>alihips</para>
        /// </summary>
        [NameInMap("PluginName")]
        [Validation(Required=false)]
        public string PluginName { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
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
