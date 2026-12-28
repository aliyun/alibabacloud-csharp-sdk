// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetValidDeductInstancesRequest : TeaModel {
        /// <summary>
        /// <para>Instance ID of the resource plan instance. You can call the <a href="https://www.alibabacloud.com/help/en/user-center/developer-reference/api-bssopenapi-2017-12-14-queryresourcepackageinstances">QueryResourcePackageInstances</a> operation to query instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas_cspm_dp_cn-***80001</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The code of the resource plan name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sas_vul_dp_cn</b>: vulnerability resource plan</description></item>
        /// <item><description><b>sas_cspm_dp_cn</b>: CSPM resource plan</description></item>
        /// <item><description><b>sas_viruspackage_dp_cn</b>: Anti-virus Edition resource plan</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sas_vul_dp_cn</para>
        /// </summary>
        [NameInMap("Modules")]
        [Validation(Required=false)]
        public string Modules { get; set; }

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
        /// <para>The status of the resource plan. Default value: valid. This parameter cannot be modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
