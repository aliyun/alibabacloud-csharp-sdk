// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeInstanceSpecInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The expiration time of the WAF instance. The value is a UNIX timestamp in the format of milliseconds.</para>
        /// <remarks>
        /// <para>For instances that use the pay-as-you-go billing method, the returned value indicates the expiration time of the trial edition.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1677168000000</para>
        /// </summary>
        [NameInMap("ExpireTime")]
        [Validation(Required=false)]
        public long? ExpireTime { get; set; }

        /// <summary>
        /// <para>The instance ID of the WAF instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-st2225l****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The specification information of the WAF instance. The information is returned as an array of <b>Code</b> and <b>Value</b> pairs. <b>Code</b> indicates the specification code, and <b>Value</b> indicates the corresponding specification value.</para>
        /// </summary>
        [NameInMap("InstanceSpecInfos")]
        [Validation(Required=false)]
        public List<DescribeInstanceSpecInfoResponseBodyInstanceSpecInfos> InstanceSpecInfos { get; set; }
        public class DescribeInstanceSpecInfoResponseBodyInstanceSpecInfos : TeaModel {
            /// <summary>
            /// <para>The specification code of the WAF instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>100</b>: indicates whether HTTPS service protection is supported.</description></item>
            /// <item><description><b>101</b>: the daily service traffic threshold.</description></item>
            /// <item><description><b>102</b>: the mitigation threshold for HTTP flood attacks.</description></item>
            /// <item><description><b>103</b>: the total number of domain names that can be added for protection.</description></item>
            /// <item><description><b>104</b>: indicates whether wildcard domain names are supported.</description></item>
            /// <item><description><b>105</b>: the number of custom mitigation policies (ACL access control) rules that can be configured.</description></item>
            /// <item><description><b>106</b>: the number of back-to-origin IP addresses for domain names.</description></item>
            /// <item><description><b>107</b>: indicates whether servers outside Alibaba Cloud are supported.</description></item>
            /// <item><description><b>108</b>: indicates whether the custom advanced web access control feature is supported.</description></item>
            /// <item><description><b>109</b>: indicates whether non-standard ports are supported.</description></item>
            /// <item><description><b>110</b>: indicates whether the scan protection feature is supported.</description></item>
            /// <item><description><b>111</b>: indicates whether data risk control is supported.</description></item>
            /// <item><description><b>112</b>: the number of data risk control records that can be configured.</description></item>
            /// <item><description><b>113</b>: the number of primary domain names (top-level domain names) that can be added for protection.</description></item>
            /// <item><description><b>114</b>: the normal service bandwidth threshold.</description></item>
            /// <item><description><b>115</b>: the number of attached domain name packages.</description></item>
            /// <item><description><b>116</b>: indicates whether adding ECS IP addresses under different Alibaba Cloud accounts as origin server IP addresses is supported.</description></item>
            /// <item><description><b>117</b>: indicates whether adding Web Hosting IP addresses as origin server IP addresses is supported.</description></item>
            /// <item><description><b>118</b>: the number of data risk control rule scenarios that can be configured.</description></item>
            /// <item><description><b>119</b>: indicates whether the semantics analysis DPI engine feature is supported.</description></item>
            /// <item><description><b>12</b>: indicates whether the service network traffic analysis feature is supported.</description></item>
            /// <item><description><b>120</b>: indicates whether ICP filing verification is required for domain names added for protection.</description></item>
            /// <item><description><b>121</b>: indicates whether custom mitigation policies (HTTP flood attack prevention) rules can be configured.</description></item>
            /// <item><description><b>122</b>: the number of custom mitigation policies (HTTP flood attack prevention) rules that can be configured.</description></item>
            /// <item><description><b>123</b>: indicates whether the region-level IP blacklist feature is supported.</description></item>
            /// <item><description><b>124</b>: indicates whether web tamper-proofing is supported.</description></item>
            /// <item><description><b>125</b>: the number of custom tamper-proofing protection rules that can be configured.</description></item>
            /// <item><description><b>126</b>: indicates whether log collection is supported.</description></item>
            /// <item><description><b>127</b>: the number of non-standard ports that can be added.</description></item>
            /// <item><description><b>128</b>: the HTTP protocol ports that can be added.</description></item>
            /// <item><description><b>129</b>: the HTTPS protocol ports that can be added.</description></item>
            /// <item><description><b>13</b>: indicates whether switching the HTTP flood protection mode is supported.</description></item>
            /// <item><description><b>130</b>: indicates whether attacker profiling is supported.</description></item>
            /// <item><description><b>131</b>: indicates whether the sensitive information leak prevention feature is supported.</description></item>
            /// <item><description><b>132</b>: the number of sensitive information leak prevention rules that can be configured.</description></item>
            /// <item><description><b>133</b>: the condition fields that can be used in custom mitigation policies and whitelist policies.</description></item>
            /// <item><description><b>134</b>: the number of attached exclusive IP addresses.</description></item>
            /// <item><description><b>135</b>: indicates whether the data dashboard feature is supported.</description></item>
            /// <item><description><b>136</b>: the number of supported data dashboards.</description></item>
            /// <item><description><b>137</b>: indicates whether the deep learning engine feature is supported.</description></item>
            /// <item><description><b>138</b>: indicates whether full logs are supported.</description></item>
            /// <item><description><b>139</b>: the storage duration of full logs.</description></item>
            /// <item><description><b>14</b>: indicates whether viewing HTTP flood attack log details is supported.</description></item>
            /// <item><description><b>140</b>: the maximum storage capacity of full logs.</description></item>
            /// <item><description><b>141</b>: indicates whether the alerting settings feature is supported.</description></item>
            /// <item><description><b>142</b>: the number of times the full log storage space can be cleared.</description></item>
            /// <item><description><b>143</b>: indicates whether custom protection rule groups are supported.</description></item>
            /// <item><description><b>144</b>: the number of custom rule groups that can be configured.</description></item>
            /// <item><description><b>145</b>: indicates whether the general gateway proxy for protection modules is supported.</description></item>
            /// <item><description><b>146</b>: indicates whether the general rule proxy for protection modules is supported.</description></item>
            /// <item><description><b>147</b>: indicates whether the security expert service platform is supported.</description></item>
            /// <item><description><b>148</b>: indicates whether trial use is supported.</description></item>
            /// <item><description><b>149</b>: indicates whether transparent proxy mode is supported.</description></item>
            /// <item><description><b>150</b>: indicates whether IPv6 is supported.</description></item>
            /// <item><description><b>151</b>: indicates whether the proactive defense feature is supported.</description></item>
            /// <item><description><b>152</b>: the number of proactive defense rules that can be configured.</description></item>
            /// <item><description><b>153</b>: indicates whether HTTP 2.0 service protection is supported.</description></item>
            /// <item><description><b>154</b>: indicates whether the domain name configuration feature is supported.</description></item>
            /// <item><description><b>155</b>: indicates whether the asset discovery feature is supported.</description></item>
            /// <item><description><b>156</b>: indicates whether pre-release testing specifications are available.</description></item>
            /// <item><description><b>157</b>: indicates whether virtual exclusive clusters are supported.</description></item>
            /// <item><description><b>158</b>: the number of ports supported by virtual exclusive clusters.</description></item>
            /// <item><description><b>159</b>: indicates whether the account security feature is supported.</description></item>
            /// <item><description><b>160</b>: the number of interfaces for account security protection.</description></item>
            /// <item><description><b>162</b>: the number of whitelist rules that can be added.</description></item>
            /// <item><description><b>163</b>: the number of custom protection rules.</description></item>
            /// <item><description><b>164</b>: the number of IP blacklist rules.</description></item>
            /// <item><description><b>167</b>: indicates whether custom scan protection configuration is supported.</description></item>
            /// <item><description><b>168</b>: the number of Global Server Load Balancing (GSLB) protected domain names.</description></item>
            /// <item><description><b>169</b>: indicates whether intelligent load balancing is supported.</description></item>
            /// <item><description><b>171</b>: indicates whether the application protection feature is supported.</description></item>
            /// <item><description><b>172</b>: the number of application protection rules.</description></item>
            /// <item><description><b>173</b>: indicates whether the typical crawler behavior identification feature is supported.</description></item>
            /// <item><description><b>176</b>: indicates whether the legitimate crawler identification feature is supported.</description></item>
            /// <item><description><b>177</b>: indicates whether the crawler threat intelligence feature is supported.</description></item>
            /// <item><description><b>181</b>: the number of traffic redirection configurations (each corresponding to a specific instance IP address and port) that can be added for transparent access.</description></item>
            /// <item><description><b>190</b>: indicates whether HTTP flood attack prevention capabilities are supported.</description></item>
            /// <item><description><b>191</b>: indicates whether account security defense capabilities are supported.</description></item>
            /// <item><description><b>192</b>: indicates whether scan attack prevention capabilities are supported.</description></item>
            /// <item><description><b>193</b>: indicates whether custom TLS security policy is supported.</description></item>
            /// <item><description><b>194</b>: indicates whether advanced settings for custom TLS security policy are supported.</description></item>
            /// <item><description><b>196</b>: indicates whether transparent access supports attaching any interface.</description></item>
            /// <item><description><b>199</b>: indicates whether origin fetch over IPv6 is supported.</description></item>
            /// <item><description><b>200</b>: indicates whether scenario-specific anti-crawler configuration is supported.</description></item>
            /// <item><description><b>201</b>: the number of scenario-specific anti-crawler configurations.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>103</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The value that corresponds to the WAF instance specification code. The value can be <b>true</b> (yes) or <b>false</b> (no), or a specific number.</para>
            /// <remarks>
            /// <para>For example, if <b>Code</b> is set to <b>103</b>, the <b>Value</b> is <b>640</b>. If <b>Code</b> is set to <b>104</b>, the <b>Value</b> is <b>true</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>640</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E906513E-F6B5-495E-98DC-7BA8****1D76</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The version of the WAF instance. Valid values:</para>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><para><b>version_3</b>: Premium Edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_4</b>: Business edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_5</b>: Ultimate Edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_exclusive_cluster</b>: virtual exclusive cluster edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_hybrid_clou_standard</b>: hybrid cloud WAF edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_pro_asia</b>: Premium Edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_business_asia</b>: Business edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_enterprise_asia</b>: Ultimate Edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_exclusive_cluster_asia</b>: virtual exclusive cluster edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_hybrid_cloud_standard_asia</b>: hybrid cloud WAF edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_elastic_bill</b>: pay-as-you-go billing method edition.</para>
        /// </description></item>
        /// <item><description><para><b>version_elastic_bill_new</b>: pay-as-you-go billing method 2.0 edition.</para>
        /// </description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><para><b>version_pro_china</b>: Premium Edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_business_china</b>: Business edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_enterprise_china</b>: Ultimate Edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_exclusive_china</b>: virtual exclusive cluster edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_hybrid_cloud_standard_china</b>: hybrid cloud WAF edition in the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>version_pro</b>: Premium Edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_business</b>: Business edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_enterprise</b>: Ultimate Edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_exclusive</b>: virtual exclusive cluster edition outside China.</para>
        /// </description></item>
        /// <item><description><para><b>version_hybrid_cloud_standard</b>: hybrid cloud WAF edition outside China.</para>
        /// </description></item>
        /// </list>
        /// <para>&lt;props=&quot;china&quot;&gt;If the returned version parameter value is not in the preceding list, confirm that you are using an Alibaba Cloud China Website (<a href="http://www.aliyun.com">www.aliyun.com</a>) account.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;If the returned version parameter value is not in the preceding list, confirm that you are using an Alibaba Cloud International Website (<a href="http://www.alibabacloud.com">www.alibabacloud.com</a>) account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>version_3</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
