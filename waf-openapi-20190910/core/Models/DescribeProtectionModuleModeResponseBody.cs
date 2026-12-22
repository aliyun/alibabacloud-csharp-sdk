// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeProtectionModuleModeResponseBody : TeaModel {
        /// <summary>
        /// <para>The current protection pattern used by the protection module. The valid values and meanings of this parameter vary based on the <b>DefenseType</b> request parameter.</para>
        /// <list type="bullet">
        /// <item><description><para>If <b>DefenseType</b> is set to <b>waf</b> (the rule protection engine), valid values of <b>Mode</b>:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Block Mode.</description></item>
        /// <item><description><b>1</b>: alert mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>If <b>DefenseType</b> is set to <b>dld</b> (the deep learning engine), valid values of <b>Mode</b>:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: alert mode.</description></item>
        /// <item><description><b>1</b>: Block Mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>If <b>DefenseType</b> is set to <b>ac_cc</b> (HTTP flood protection), valid values of <b>Mode</b>:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: protection mode.</description></item>
        /// <item><description><b>1</b>: protection-emergency mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>If <b>DefenseType</b> is set to <b>antifraud</b> (data risk control), valid values of <b>Mode</b>:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: alert mode.</description></item>
        /// <item><description><b>1</b>: Block Mode.</description></item>
        /// <item><description><b>2</b>: strict Block Mode.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>If <b>DefenseType</b> is set to <b>normalized</b> (proactive defense), valid values of <b>Mode</b>:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: alert mode.</description></item>
        /// <item><description><b>1</b>: Block Mode.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public int? Mode { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DE14845A-F46F-59BE-B8F7-6ED7A787D213</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
