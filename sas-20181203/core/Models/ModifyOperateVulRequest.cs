// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyOperateVulRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You must use different tokens for different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. Valid values: <b>true</b>: only prechecks the request and does not perform the actual operation; <b>false</b>: performs the actual operation.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The source identifier of the request. Set the value to <b>sas</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas</para>
        /// </summary>
        [NameInMap("From")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>The information about the vulnerabilities to be processed. This parameter is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: The name of the vulnerability.</description></item>
        /// <item><description><b>uuid</b>: The UUID of the server where the vulnerability exists.</description></item>
        /// <item><description><b>tag</b>: The tag of the vulnerability. Valid values:<list type="bullet">
        /// <item><description><b>oval</b>: Linux software vulnerability.</description></item>
        /// <item><description><b>system</b>: Windows system vulnerability.</description></item>
        /// <item><description><b>cms</b>: Web-CMS vulnerability.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>For other vulnerability types, you can call the <a href="~~DescribeVulList~~">DescribeVulList</a> operation to obtain the vulnerability information.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>isFront</b>: Specifies whether the Windows patch is a prerequisite patch. This parameter is required only when you process Windows system vulnerabilities. You can ignore this parameter when you process other types of vulnerabilities. Valid values:<list type="bullet">
        /// <item><description><b>0</b>: No.</description></item>
        /// <item><description><b>1</b>: Yes.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>You can process multiple vulnerabilities at a time. Separate multiple pieces of vulnerability information with commas (,). You can call the <a href="~~DescribeVulList~~">DescribeVulList</a> operation to obtain the vulnerability information.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;alilinux2:2.1903:ALINUX2-SA-2022:0007&quot;,&quot;uuid&quot;:&quot;a3bb82a8-a3bd-4546-acce-45ac34af****&quot;,&quot;tag&quot;:&quot;oval&quot;,&quot;isFront&quot;:0},{&quot;name&quot;:&quot;alilinux2:2.1903:ALINUX2-SA-2022:0007&quot;,&quot;uuid&quot;:&quot;98a6fecc-88cd-46f2-8e35-f808a388****&quot;,&quot;tag&quot;:&quot;oval&quot;,&quot;isFront&quot;:0}]</para>
        /// </summary>
        [NameInMap("Info")]
        [Validation(Required=false)]
        public string Info { get; set; }

        /// <summary>
        /// <para>The operation to perform on the vulnerability. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>vul_fix</b>: Fixes the vulnerability.</description></item>
        /// <item><description><b>vul_verify</b>: Verifies the vulnerability.</description></item>
        /// <item><description><b>vul_ignore</b>: Ignores the vulnerability.</description></item>
        /// <item><description><b>vul_undo_ignore</b>: Cancels ignoring the vulnerability.</description></item>
        /// <item><description><b>vul_delete</b>: Deletes the vulnerability.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vul_fix</para>
        /// </summary>
        [NameInMap("OperateType")]
        [Validation(Required=false)]
        public string OperateType { get; set; }

        /// <summary>
        /// <para>The reason for ignoring the vulnerability.</para>
        /// <remarks>
        /// <para>This parameter is required only when the operation to perform on the vulnerability is <b>ignore</b> (that is, <b>OperateType</b> is set to <b>vul_ignore</b>).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>not operate</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The ID of the primary account of the member accounts in the resource folder.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of the vulnerability to be processed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cve</b>: Linux software vulnerability.</description></item>
        /// <item><description><b>sys</b>: Windows system vulnerability.</description></item>
        /// <item><description><b>cms</b>: Web-CMS vulnerability.</description></item>
        /// <item><description><b>emg</b>: Emergency vulnerability.</description></item>
        /// <item><description><b>app</b>: Application vulnerability.</description></item>
        /// <item><description><b>sca</b>: Software composition analysis vulnerability.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You cannot execute vulnerability fix operations for emergency vulnerabilities, application vulnerabilities, or software composition analysis vulnerabilities.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cve</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
