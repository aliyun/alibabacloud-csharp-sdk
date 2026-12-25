// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CreateForecastAgentRequest : TeaModel {
        /// <summary>
        /// <para>The region where the data lake resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DataRegion")]
        [Validation(Required=false)]
        public string DataRegion { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the DryRun mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables the DryRun mode.</description></item>
        /// <item><description>false (default): disables the DryRun mode.</description></item>
        /// </list>
        /// <para>The DryRun mode is used to test API calls and verify whether you have the required permissions on the corresponding resources and whether the request parameters are correctly configured. When the DryRun mode is enabled, KMS always returns a failure and the failure reason. The failure reasons include the following:</para>
        /// <list type="bullet">
        /// <item><description>DryRunOperationError: The request would succeed if the DryRun parameter is not specified.</description></item>
        /// <item><description>ValidationError: The parameters specified in the request are invalid.</description></item>
        /// <item><description>AccessDeniedError: You are not authorized to perform this operation on the KMS resource.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

    }

}
