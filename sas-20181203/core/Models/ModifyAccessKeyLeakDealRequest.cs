// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyAccessKeyLeakDealRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the AccessKey leak record.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeAccesskeyLeakList~~">DescribeAccesskeyLeakList</a> operation to obtain this parameter. This parameter and the <b>IdList</b> parameter cannot both be empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The list of AccessKey leak record IDs.</para>
        /// </summary>
        [NameInMap("IdList")]
        [Validation(Required=false)]
        public List<long?> IdList { get; set; }

        /// <summary>
        /// <para>The remarks for processing the AccessKey leak record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>disabled.</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The method used to process the AccessKey leak information. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>manual</b>: Manually processes the record.</description></item>
        /// <item><description><b>disable</b>: Disables the AccessKey.</description></item>
        /// <item><description><b>add-whitelist</b>: Adds the AccessKey to the whitelist.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>disable</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
