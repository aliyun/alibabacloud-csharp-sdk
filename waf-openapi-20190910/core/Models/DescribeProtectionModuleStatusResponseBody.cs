// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeProtectionModuleStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The enabling status of the protection feature module. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The feature module is disabled.</description></item>
        /// <item><description><b>1</b>: The feature module is enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ModuleStatus")]
        [Validation(Required=false)]
        public int? ModuleStatus { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19160D5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
