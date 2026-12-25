// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetMetaAgentTrialPurchaseStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The historical purchase status of the trial package for the current Alibaba Cloud account, including expired and discontinued records. This does not indicate that the current entitlements are valid.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetMetaAgentTrialPurchaseStatusResponseBodyData Data { get; set; }
        public class GetMetaAgentTrialPurchaseStatusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether a trial package has been purchased, including expired and discontinued records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("HasPurchasedTrialPackage")]
            [Validation(Required=false)]
            public bool? HasPurchasedTrialPackage { get; set; }

            /// <summary>
            /// <para>Indicates whether to remind associated instances to perform asset inventory. The value is true if a trial package has been purchased and the current tenant has no instances with a successful inventory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("ShouldShowInventoryReminder")]
            [Validation(Required=false)]
            public bool? ShouldShowInventoryReminder { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C1CB646-1DE4-4AD0-B4A4-7D47DD52E931</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.</description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
