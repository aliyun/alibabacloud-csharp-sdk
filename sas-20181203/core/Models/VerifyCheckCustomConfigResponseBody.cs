// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class VerifyCheckCustomConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of check parameters that failed the configuration check.</para>
        /// </summary>
        [NameInMap("ErrorCheckConfigs")]
        [Validation(Required=false)]
        public List<VerifyCheckCustomConfigResponseBodyErrorCheckConfigs> ErrorCheckConfigs { get; set; }
        public class VerifyCheckCustomConfigResponseBodyErrorCheckConfigs : TeaModel {
            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ConfigEqualIllegal</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Custom parameter is not equal to corresponding check parameter</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The related configurations that caused the error.</para>
            /// </summary>
            [NameInMap("LinkErrorConfigs")]
            [Validation(Required=false)]
            public List<VerifyCheckCustomConfigResponseBodyErrorCheckConfigsLinkErrorConfigs> LinkErrorConfigs { get; set; }
            public class VerifyCheckCustomConfigResponseBodyErrorCheckConfigsLinkErrorConfigs : TeaModel {
                /// <summary>
                /// <para>The name of the configuration item for the check item. The name is unique within the same check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IpLists</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the user check configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IP Lists</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The type of the parameter that caused the error. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>repair</b>: repair parameter.</description></item>
                /// <item><description><b>custom</b>: custom configuration parameter.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>repair</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The name of the custom configuration item for the check item. The name is unique within the same check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IpList</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The type of the parameter that caused the error. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>custom</b>: custom configuration parameter.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>custom</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The user-configured value string of the custom configuration item for the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.12.4.XX</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The error codes returned for the custom check item validation.</para>
        /// </summary>
        [NameInMap("ErrorCheckCustomConfig")]
        [Validation(Required=false)]
        public VerifyCheckCustomConfigResponseBodyErrorCheckCustomConfig ErrorCheckCustomConfig { get; set; }
        public class VerifyCheckCustomConfigResponseBodyErrorCheckCustomConfig : TeaModel {
            /// <summary>
            /// <para>The error code returned when the validation fails. This parameter is not returned when the validation succeeds. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CspmVerifyCheckCustomItemNoPass</b>: The asset failed the configured custom rule.</description></item>
            /// <item><description><b>CspmVerifyCheckCustomItemError</b>: A validation error occurred because the input rule is invalid.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CspmVerifyCheckCustomItemNoPass</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The exception information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Creation verification failed.</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

        }

        /// <summary>
        /// <para>The list of repair parameters that failed the configuration check.</para>
        /// </summary>
        [NameInMap("ErrorRepairConfigs")]
        [Validation(Required=false)]
        public List<VerifyCheckCustomConfigResponseBodyErrorRepairConfigs> ErrorRepairConfigs { get; set; }
        public class VerifyCheckCustomConfigResponseBodyErrorRepairConfigs : TeaModel {
            /// <summary>
            /// <para>The error code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ConfigEqualIllegal</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The error message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Repair parameter is not equal to corresponding check parameter</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The related configurations that caused the error.</para>
            /// </summary>
            [NameInMap("LinkErrorConfigs")]
            [Validation(Required=false)]
            public List<VerifyCheckCustomConfigResponseBodyErrorRepairConfigsLinkErrorConfigs> LinkErrorConfigs { get; set; }
            public class VerifyCheckCustomConfigResponseBodyErrorRepairConfigsLinkErrorConfigs : TeaModel {
                /// <summary>
                /// <para>The name of the configuration item for the check item. The name is unique within the same check item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IpList</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The display name of the user check configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Ip List</para>
                /// </summary>
                [NameInMap("ShowName")]
                [Validation(Required=false)]
                public string ShowName { get; set; }

                /// <summary>
                /// <para>The type of the parameter that caused the error. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>repair</b>: repair parameter.</description></item>
                /// <item><description><b>custom</b>: custom configuration parameter.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>custom</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The name of the repair configuration item for the check item. The name is unique within the same check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IpLists</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The type of the parameter that caused the error. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>repair</b>: repair parameter.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>repair</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The name of the repair parameter for the check item. The name is unique within the same check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.26.49.XX</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7532B7EE-7CE7-5F4D-BF04-B12447DD****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
