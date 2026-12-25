// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CheckTrialFixCountRequest : TeaModel {
        /// <summary>
        /// <para>The information about the vulnerability to be handled. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: The name of the vulnerability.</description></item>
        /// <item><description><b>uuid</b>: The UUID of the server where the vulnerability exists.</description></item>
        /// <item><description><b>tag</b>: The tag of the vulnerability. Valid values:<list type="bullet">
        /// <item><description><b>oval</b>: Linux software vulnerability</description></item>
        /// <item><description><b>system</b>: Windows system vulnerability</description></item>
        /// <item><description><b>cms</b>: Web-CMS vulnerability</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Pass this parameter by using Info or by using a combination of VulNames and Uuids.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;oval:com.redhat.rhsa:def:20192143&quot;,&quot;uuid&quot;:&quot;80ee3226-1f96-4da0-a3ed-55c104e2****&quot;,&quot;tag&quot;:&quot;oval&quot;}]</para>
        /// </summary>
        [NameInMap("Info")]
        [Validation(Required=false)]
        public string Info { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of the vulnerability to be fixed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cve</b>: Linux vulnerability</description></item>
        /// <item><description><b>sys</b>: Windows vulnerability</description></item>
        /// <item><description><b>cms</b>: Web-CMS vulnerability</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cve</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The list of server UUIDs.</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public List<string> Uuids { get; set; }

        /// <summary>
        /// <para>The collection of vulnerability names.</para>
        /// </summary>
        [NameInMap("VulNames")]
        [Validation(Required=false)]
        public List<string> VulNames { get; set; }

    }

}
